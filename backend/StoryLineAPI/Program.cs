using Google.Apis.Auth.OAuth2;
using Google.Cloud.BigQuery.V2;
using StoryLineAPI.Models;
using StoryLineAPI.Services;

namespace StoryLineAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            // ProjectId comes from appsettings.json, CredentialsPath from User Secrets
            var bqSettings = builder.Configuration.GetSection("BigQuery");
            var credential = GoogleCredential.FromFile(bqSettings["CredentialsPath"]);
            var bqClient = BigQueryClient.Create(bqSettings["ProjectId"], credential);
            builder.Services.AddSingleton(bqClient);
            builder.Services.AddScoped<BigQuerySearchService>();

            // CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("Frontend", policy =>
                    policy.WithOrigins("http://localhost:4200")
                          .AllowAnyHeader()
                          .AllowAnyMethod());
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.UseCors("Frontend");
            app.UseAuthorization();


            // Advanced search: runs a GDELT search on BigQuery
            app.MapPost("/api/gdelt-search", async (GdeltSearchRequest request, BigQuerySearchService search) =>
            {
                try
                {
                    var result = await search.SearchAsync(request);
                    return Results.Ok(result);
                }
                catch (GdeltSearchException ex)
                {
                    // A problem the user can fix: bad dates, too big, etc.
                    return Results.BadRequest(new { error = ex.Message });
                }
            });

            var summaries = new[]
            {
                "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
            };

            app.MapGet("/weatherforecast", (HttpContext httpContext) =>
            {
                var forecast = Enumerable.Range(1, 5).Select(index =>
                    new WeatherForecast
                    {
                        Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                        TemperatureC = Random.Shared.Next(-20, 55),
                        Summary = summaries[Random.Shared.Next(summaries.Length)]
                    })
                    .ToArray();
                return forecast;
            })
            .WithName("GetWeatherForecast");

            app.Run();
        }
    }
}
