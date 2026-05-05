namespace AI.MealPlanner.Api.Domain.Models
{
    public class MealPlanResponse
    {
        public List<MealDay> MealPlan { get; set; }
        public List<string> GroceryList { get; set; }
    }

    public class MealDay
    {
        public int Day { get; set; }
        public Meal Breakfast { get; set; }
        public Meal Lunch { get; set; }
        public Meal Dinner { get; set; }
        public int TotalCalories { get; set; }
        public int Cost { get; set; }
    }

    public class Meal
    {
        public string Dish { get; set; }
        public int Calories { get; set; }
    }
}