using AI.MealPlanner.Api.Application.Services;
using AI.MealPlanner.Api.Controllers;
using AI.MealPlanner.Api.Infrastructure.AI;
using AI.MealPlanner.Api.Infrastructure.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AI.MealPlanner.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            //Bind Configuration
            builder.Services.Configure<OpenRouterOptions>(builder.Configuration.GetSection("OpenRouter"));

            //Register HttpClient

            builder.Services.AddHttpClient<IAIService, AIService>((serviceProvider, client) =>
            {
                var options = serviceProvider
                              .GetRequiredService<IOptions<OpenRouterOptions>>()
                              .Value;
                client.BaseAddress = new Uri(options.BaseUrl);
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {options.ApiKey}");
            });

            builder.Services.AddScoped<IMealPlannerService, MealPlannerService>();

            builder.Services.AddControllers()
                .ConfigureApiBehaviorOptions(options =>
                {
                    options.InvalidModelStateResponseFactory = context =>
                    {
                        var errors = context.ModelState
                            .Where(e => e.Value.Errors.Count > 0)
                            .Select(e => e.Value.Errors.First().ErrorMessage)
                            .ToList();

                        var response = ApiResponse<string>.FailureResponse(string.Join(", ", errors));

                        return new BadRequestObjectResult(response);
                    };
                });

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngular",
                    policy =>
                    {
                        policy.WithOrigins("http://localhost:4200")
                              .AllowAnyHeader()
                              .AllowAnyMethod();
                    });
            });

            builder.Services.AddMemoryCache();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors("AllowAngular");

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
