using AI.MealPlanner.Api.Domain.Models;

namespace AI.MealPlanner.Api.Application.Services
{
    public interface IMealPlannerService
    {
        Task<MealPlanResponse> GenerateMealPlanAsync(MealPlanRequest request);
    }
}
