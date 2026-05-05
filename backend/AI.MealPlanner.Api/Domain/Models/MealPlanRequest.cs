using System.ComponentModel.DataAnnotations;

namespace AI.MealPlanner.Api.Domain.Models
{
    public class MealPlanRequest
    {
        [Range(1, 7, ErrorMessage = "Days must be between 1 and 7")]
        public int Days { get; set; }

        [Range(50, 2000, ErrorMessage = "Budget must be between 50 and 2000 INR")]
        public int BudgetPerDay { get; set; }

        [Required]
        [RegularExpression("vegetarian|non-vegetarian|vegan",
            ErrorMessage = "DietType must be vegetarian, non-vegetarian, or vegan")]
        public string DietType { get; set; }
    }
}
