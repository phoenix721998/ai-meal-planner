using System.Text.Json;
using AI.MealPlanner.Api.Domain.Models;
using AI.MealPlanner.Api.Infrastructure.AI;
using Microsoft.Extensions.Caching.Memory;

namespace AI.MealPlanner.Api.Application.Services
{
    public class MealPlannerService : IMealPlannerService
    {
        private readonly IAIService _aiService;
        private readonly ILogger<MealPlannerService> _logger;
        private readonly IMemoryCache _cache;

        public MealPlannerService(IAIService aiService, ILogger<MealPlannerService> logger, IMemoryCache cache)
        {
            _aiService = aiService;
            _cache = cache;
            _logger = logger;
        }

        public async Task<MealPlanResponse> GenerateMealPlanAsync(MealPlanRequest request)
        {
            var cacheKey = $"mealplan_{request.Days}_{request.BudgetPerDay}_{request.DietType?.Trim().ToLower()}";
            if (_cache.TryGetValue(cacheKey, out MealPlanResponse mealPlanResponse))
            {
                _logger.LogInformation("Returning cached meal plan");
                return mealPlanResponse;
            }

            var prompt = BuildPrompt(request);

            var rawContent = await _aiService.GenerateMealPlanAsync(prompt);

            if (string.IsNullOrWhiteSpace(rawContent) || !rawContent.Trim().EndsWith("}"))
            {
                _logger.LogError("Incomplete JSON detected");
                throw new Exception("AI response truncated");
            }

            try
            {
                var result = ParseResponse(rawContent);
                
                ValidateMealPlan(result, request);

                _logger.LogInformation("Caching meal plan for key: {CacheKey}", cacheKey);
                // Cache for 10 minutes
                _cache.Set(cacheKey, result, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10),
                    SlidingExpiration = TimeSpan.FromMinutes(2)
                });

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to parse AI response: {Response}", rawContent);
                throw;
            }
        }

        private string BuildPrompt(MealPlanRequest request)
        {
            return $@"
                        Generate a {request.Days}-day Indian {request.DietType} meal plan under {request.BudgetPerDay} 
                        INR per day.

                        IMPORTANT:
                        - Do NOT exceed {request.Days} days
                        - Ensure complete valid JSON output
                        - Do NOT truncate response
                    Return JSON in this exact format:
                    {{
                      ""mealPlan"": [
                        {{
                          ""day"": number,
                          ""breakfast"": {{ ""dish"": string, ""calories"": number }},
                          ""lunch"": {{ ""dish"": string, ""calories"": number }},
                          ""dinner"": {{ ""dish"": string, ""calories"": number }},
                          ""totalCalories"": number,
                          ""cost"": number
                        }}
                      ],
                      ""groceryList"": [string]
                    }}";
        }

        private MealPlanResponse ParseResponse(string rawContent)
        {
            try
            {
                var cleaned = CleanJson(rawContent);

                var mealPlan = JsonSerializer.Deserialize<MealPlanResponse>(cleaned,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (mealPlan == null || mealPlan.MealPlan == null || mealPlan.GroceryList == null)
                {
                    throw new Exception("Incomplete AI response");
                }

                return mealPlan;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to parse AI response: {Response}", rawContent);
                throw new Exception("AI returned invalid format");
            }
        }

        private string CleanJson(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            // Remove markdown if present
            input = input.Replace("```json", "")
                         .Replace("```", "");

            return input.Trim();
        }

        private void ValidateMealPlan(MealPlanResponse response, MealPlanRequest request)
        {
            if (response.MealPlan == null || response.MealPlan.Count != request.Days)
            {
                throw new Exception("AI returned incorrect number of days");
            }

            foreach (var day in response.MealPlan)
            {
                if (day.Cost > request.BudgetPerDay)
                {
                    _logger.LogWarning("Cost exceeded: {Cost} > {Budget}", day.Cost, request.BudgetPerDay);
                    throw new Exception("AI exceeded budget constraint");
                }

                if (day.TotalCalories <= 0)
                {
                    throw new Exception("Invalid calorie data");
                }
            }
        }
    }
}