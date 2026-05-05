using AI.MealPlanner.Api.Infrastructure.Configuration;
using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace AI.MealPlanner.Api.Infrastructure.AI
{
    public class AIService : IAIService
    {
        private readonly HttpClient _httpClient;
        private readonly OpenRouterOptions _options;
        private readonly ILogger<AIService> _logger;
        public AIService(HttpClient httpClient, IOptions<OpenRouterOptions> options, ILogger<AIService> logger)
        {
            _httpClient = httpClient;
            _options = options.Value;
            _logger = logger;
        }
        public async Task<string> GenerateMealPlanAsync(string planPrompt)
        {
            var requestBody = new
            {
                model = _options.Model,
                messages = new[]
                {
                    new { role = "system", content = "You are a nutrition assistant. Always return JSON in this EXACT schema." },
                    new { role = "user", content = planPrompt }
                }
            };

            var requestJson = JsonSerializer.Serialize(requestBody);

            var request = new HttpRequestMessage(HttpMethod.Post, "chat/completions")
            {
                Content = new StringContent(requestJson, Encoding.UTF8, "application/json")
            };

            try
            {
                _logger.LogInformation("Request JSON: {Json}", requestJson);
                var response = await _httpClient.SendAsync(request);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("AI API Error: {StatusCode} - {Response}", response.StatusCode, responseContent);
                    throw new Exception("Error Calling AI API");
                }

                var responseJson = JsonNode.Parse(responseContent);

                // Extract inner content string
                var content = responseJson?["choices"]?[0]?["message"]?["content"]?.ToString();

                if (string.IsNullOrEmpty(content))
                {
                    _logger.LogError("AI response content is empty");
                    throw new Exception("Invalid AI response");
                }

                return content;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while calling AI API");
                throw;
            }
        }
    }
}
