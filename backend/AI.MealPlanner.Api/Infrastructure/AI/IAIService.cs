namespace AI.MealPlanner.Api.Infrastructure.AI
{
    public interface IAIService
    {
        Task<string> GenerateMealPlanAsync(string planPrompt);
    }
}
