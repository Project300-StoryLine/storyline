using Google.Apis.Auth.OAuth2;
using Google.Cloud.BigQuery.V2;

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

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            // checks the BigQuery connection with a dry run
            // A dry run is free. It only asks how much the query would scan
            app.MapGet("/api/bigquery-test", async (BigQueryClient client) =>
            {
                var sql = @"SELECT DocumentIdentifier
                            FROM `gdelt-bq.gdeltv2.gkg_partitioned`
                            WHERE _PARTITIONTIME = TIMESTAMP('2026-11-17')
                            LIMIT 5";

                var job = await client.CreateQueryJobAsync(sql, parameters: null,
                    new QueryOptions { DryRun = true });

                return Results.Ok(new
                {
                    connected = true,
                    bytesWouldProcess = job.Resource.Statistics.TotalBytesProcessed
                });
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
