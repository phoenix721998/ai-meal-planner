using AI.MealPlanner.Api.Application.Services;
using AI.MealPlanner.Api.Domain.Models;
using AI.MealPlanner.Api.Infrastructure.AI;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace AI.MealPlanner.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MealPlanController : ControllerBase
    {
        private readonly IMealPlannerService _mealPlannerService;
        private readonly ILogger<MealPlanController> _logger;

        public MealPlanController(IAIService aIService,IMealPlannerService mealPlannerService, ILogger<MealPlanController> logger)
        {
            _mealPlannerService = mealPlannerService;
            _logger = logger;
        }

        [HttpPost("generate")]
        public async Task<ActionResult<ApiResponse<MealPlanResponse>>> GenerateMealPlan([FromBody] MealPlanRequest request)
        {
            try
            {
                var result = await _mealPlannerService.GenerateMealPlanAsync(request);

                return Ok(ApiResponse<MealPlanResponse>.SuccessResponse(result));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating meal plan");
                return StatusCode(500, ApiResponse<string>.FailureResponse("Failed to generate meal plan"));
            }
        }
    }
}
