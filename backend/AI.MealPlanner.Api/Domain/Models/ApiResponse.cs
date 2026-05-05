namespace AI.MealPlanner.Api.Controllers
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public T Data { get; set; }
        public string Error { get; set; }

        public static ApiResponse<T> SuccessResponse(T data)
        {
            return new ApiResponse<T>
            {
                Success = true,
                Data = data,
                Error = null
            };
        }

        public static ApiResponse<T> FailureResponse(string error)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Data = default,
                Error = error
            };
        }
    }
}