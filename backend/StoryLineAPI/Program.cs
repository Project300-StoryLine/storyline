using Google.Apis.Auth.OAuth2;
using Google.Cloud.BigQuery.V2;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Data;
using StoryLineAPI.Models;
using StoryLineAPI.Services;

namespace StoryLineAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
            // Add services to the container.
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddDbContext<StoryLineDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("StoryLine")));

            // BigQuery (advanced search)
            // Only set up if this machine has a key path in User Secrets,
            // so the API still runs for anyone who hasn't set BigQuery up
            var bqSettings = builder.Configuration.GetSection("BigQuery");
            var credentialsPath = bqSettings["CredentialsPath"];

            if (!string.IsNullOrWhiteSpace(credentialsPath))
            {
                var credential = GoogleCredential.FromFile(credentialsPath);
                var bqClient = BigQueryClient.Create(
                    bqSettings["ProjectId"] ?? "p300-gdelt",
                    credential);

                builder.Services.AddSingleton(bqClient);
                builder.Services.AddScoped<BigQuerySearchService>();
            }

            builder.Services.AddCors(options =>
            {
                options.AddPolicy(name: MyAllowSpecificOrigins,
                    policy =>
                    {
                        policy.WithOrigins("http://localhost:4200")
                            .AllowAnyHeader()
                            .AllowAnyMethod();
                    });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.UseCors(MyAllowSpecificOrigins);

            // GET /articles
            // Retrieve articles for the news feed without DTOs.
            app.MapGet("/articles", async (int? limit, StoryLineDbContext db) =>
            {
                int batchLimit = Math.Clamp(limit ?? 100, 1, 200);

                var articles = await db.Articles
                    .AsNoTracking()
                    .Take(batchLimit)
                    .ToListAsync();

                return Results.Ok(articles);
            })
            .WithName("GetArticles");

            // GET /articles/{id}
            // Retrieve an individual article without loading related GDELT data.
            app.MapGet("/articles/{id:guid}", async (Guid id, StoryLineDbContext db) =>
            {
                var article = await db.Articles.FindAsync(id);

                if (article == null)
                    return Results.NotFound();

                return Results.Ok(article);
            })
            .WithName("GetArticleByID");

            // GET /articles/{id}/themes
            // Retrieve only the human-readable GKG themes for an article.
            app.MapGet("/articles/{id:guid}/themes", async (Guid id, StoryLineDbContext db) =>
            {
                var themes = await db.ArticleThemes
                    .AsNoTracking()
                    .Where(theme => theme.ArticleId == id)
                    .Select(theme => new
                    {
                        Code = theme.GkgThemeCode,
                        Label = theme.GkgTheme.Label
                    })
                    .ToListAsync();

                return Results.Ok(themes);
            })
            .WithName("GetArticleThemes");

            // POST /api/gdelt-search
            // Advanced search: runs a GDELT search on BigQuery
            app.MapPost("/api/gdelt-search", async (
                GdeltSearchRequest request,
                [FromServices] BigQuerySearchService? search) =>
            {
                // No key set up on this machine, so the service was never registered
                if (search == null)
                {
                    return Results.Json(
                        new
                        {
                            error = "BigQuery search isn't set up on this machine."
                        },
                        statusCode: 503);
                }

                try
                {
                    var result = await search.SearchAsync(request);
                    return Results.Ok(result);
                }
                catch (GdeltSearchException ex)
                {
                    // A problem the user can fix: bad dates, too big, etc.
                    return Results.BadRequest(
                        new { error = ex.Message });
                }
            });

            app.Run();
        }
    }
}