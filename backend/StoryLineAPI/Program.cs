using Google.Apis.Auth.OAuth2;
using Google.Cloud.BigQuery.V2;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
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

            builder.Services.AddScoped<RelatedArticleService>();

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

            // GET /stories
            // Retrieve all stories
            app.MapGet("/stories", async (int? limit, StoryLineDbContext db) =>
            {
                int batchLimit = Math.Clamp(limit ?? 100, 1, 200);

                var stories = await db.Stories
                    .AsNoTracking()
                    .Where(s => s.Articles.Count >= 2)
                    .OrderByDescending(s => s.Id) // Recommended before .Take() for deterministic results
                    .Take(batchLimit)
                    .Select(s => new
                    {
                        s.Id,
                        s.Title,
                        Articles = s.Articles.Select(a => new
                        {
                            a.Id,
                            a.Title,
                            a.Link,
                            a.Source,
                            a.PubDate,
                            a.ImageUrl
                        })
                    })
                    .ToListAsync();

                return Results.Ok(stories);
            })
            .WithName("GetStories");

            // GET /stories
            // Retrieve all stories
            app.MapGet("/stories/{id:guid}", async (Guid id, StoryLineDbContext db) =>
            {
                var story = await db.Stories
                    .AsNoTracking()
                    .Where(s => s.Id == id)
                    .Select(s => new
                    {
                        s.Id,
                        s.Title,
                        Articles = s.Articles
                            .OrderByDescending(a => a.PubDate)
                            .Select(a => new
                            {
                                a.Id,
                                a.Title,
                                a.Link,
                                a.Source,
                                a.PubDate,
                                a.ImageUrl,
                                a.Category
                            })
                            .ToList()
                    })
                    .FirstOrDefaultAsync();

                if (story == null)
                    return Results.NotFound();

                return Results.Ok(story);
            })
            .WithName("GetStoryByID");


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

            // GET /articles/{id}/intelligence
            // Retrieve processed GDELT intelligence for an individual article.
            app.MapGet("/articles/{id:guid}/intelligence", async (Guid id, StoryLineDbContext db) =>
            {
                var article = await db.Articles
                    .AsNoTracking()
                    .Where(article => article.Id == id)
                    .Select(article => new
                    {
                        article.Locations,
                        article.V2Persons,
                        article.V2Organizations,
                        article.V2Tone
                    })
                    .FirstOrDefaultAsync();

                if (article == null)
                    return Results.NotFound();

                var locations = GetProcessedLocations(article.Locations);

                var people = GetUniqueEntities(
                    ParseEntities(article.V2Persons));

                var organisations = GetUniqueEntities(
                    ParseEntities(article.V2Organizations));

                var tone = ParseTone(article.V2Tone);

                return Results.Ok(new
                {
                    locations,
                    people,
                    organisations,
                    tone
                });
            })
            .WithName("GetArticleIntelligence");

            // GET /articles/{id}/related
            // Retrieve related articles ranked by shared GDELT intelligence.
            app.MapGet("/articles/{id:guid}/related", async (
                Guid id,
                int? limit,
                RelatedArticleService relatedArticleService) =>
            {
                var relatedArticles = await relatedArticleService
                    .GetRelatedArticlesAsync(id, limit);

                return Results.Ok(relatedArticles);
            })
            .WithName("GetRelatedArticles");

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

        // GDELT Intelligence parsing

        private sealed record GdeltLocation(
            string Name,
            string CountryCode);

        private sealed record ParsedGdeltLocation(
            GdeltLocation Location,
            string Type);

        private sealed record GdeltEntity(
            string Name,
            int? Count);

        private sealed record GdeltToneMetric(
            string Label,
            double Value,
            string DisplayValue);

        // Parse GDELT locations and remove malformed entries and duplicates.
        private static List<ParsedGdeltLocation> ParseLocations(
            string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return [];

            var locations = raw
                .Split(';', StringSplitOptions.RemoveEmptyEntries)
                .Select(entry => entry.Trim())
                .Select(entry =>
                {
                    var fields = entry.Split('#');

                    if (fields.Length < 7)
                        return null;

                    var type = fields[0].Trim();
                    var name = fields[1].Trim();
                    var countryCode = fields[2].Trim();

                    if (string.IsNullOrWhiteSpace(name))
                        return null;

                    // Convert GDELT country codes to standard country names.
                    if (type == "1")
                    {
                        name = GetCountryName(countryCode) ?? name;
                    }

                    // Remove repeated adjacent name parts.
                    var parts = name
                        .Split(',')
                        .Select(part => part.Trim())
                        .Where(part => !string.IsNullOrWhiteSpace(part))
                        .ToList();

                    var cleanedParts = parts
                        .Where((part, index) =>
                            index == 0 ||
                            !part.Equals(
                                parts[index - 1],
                                StringComparison.OrdinalIgnoreCase))
                        .ToList();

                    name = string.Join(", ",
                        cleanedParts.Where(part =>
                            !part.Equals(
                                "city of",
                                StringComparison.OrdinalIgnoreCase)));

                    var location = new GdeltLocation(
                        name,
                        countryCode);

                    return new ParsedGdeltLocation(location, type);
                })
                .Where(location => location != null)
                .Select(location => location!)
                .ToList();

            // Deduplicate equivalent location names, keeping the first occurrence.
            var seen = new HashSet<string>();

            return locations
                .Where(location =>
                    seen.Add(NormaliseText(location.Location.Name)))
                .ToList();
        }

        // Process locations, suppressing redundant country-level entries
        // when more specific locations from the same country are available.
        private static List<GdeltLocation> GetProcessedLocations(
            string? raw)
        {
            var locations = ParseLocations(raw);

            // Identify countries which also have more specific locations.
            var countriesWithSpecificLocations = locations
                .Where(location => location.Type != "1")
                .Select(location =>
                    NormaliseText(location.Location.CountryCode))
                .Where(countryCode => !string.IsNullOrWhiteSpace(countryCode))
                .ToHashSet();

            // Remove country-level entries where specific locations
            // for that same country are already present.
            return locations
                .Where(location =>
                    location.Type != "1" ||
                    !countriesWithSpecificLocations.Contains(
                        NormaliseText(location.Location.CountryCode)))
                .Select(location => location.Location)
                .ToList();
        }

        // Convert a country code into its standard country name.
        private static string? GetCountryName(string? countryCode)
        {
            if (string.IsNullOrWhiteSpace(countryCode))
                return null;

            // EI is a GDELT code for Ireland rather than the ISO region code IE.
            var normalisedCode = countryCode.Trim().ToUpperInvariant() == "EI"
                ? "IE"
                : countryCode.Trim();

            try
            {
                return new RegionInfo(normalisedCode).EnglishName;
            }
            catch (ArgumentException)
            {
                // Unknown or unsupported region code.
                return null;
            }
        }

        // Parse People and Organisations using the same GDELT format.
        private static List<GdeltEntity> ParseEntities(
            string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return [];

            return raw
                .Split(';', StringSplitOptions.RemoveEmptyEntries)
                .Select(entry => entry.Trim())
                .Where(entry => !string.IsNullOrWhiteSpace(entry))
                .Select(entry =>
                {
                    // The final comma separates the entity name from its GDELT count.
                    var separatorIndex = entry.LastIndexOf(',');

                    if (separatorIndex == -1)
                    {
                        return new GdeltEntity(entry, null);
                    }

                    var name = entry[..separatorIndex].Trim();
                    var countText = entry[(separatorIndex + 1)..].Trim();

                    if (string.IsNullOrWhiteSpace(name) ||
                        string.IsNullOrWhiteSpace(countText) ||
                        !int.TryParse(
                            countText,
                            NumberStyles.Integer,
                            CultureInfo.InvariantCulture,
                            out var count))
                    {
                        return new GdeltEntity(entry, null);
                    }

                    return new GdeltEntity(name, count);
                })
                .ToList();
        }

        // Remove duplicate entities, keeping the first occurrence.
        private static List<GdeltEntity> GetUniqueEntities(
            List<GdeltEntity> entities)
        {
            var seen = new HashSet<string>();

            return entities
                .Where(entity =>
                {
                    var key = NormaliseText(entity.Name);

                    return !string.IsNullOrWhiteSpace(key) &&
                           seen.Add(key);
                })
                .ToList();
        }

        // Parse the seven GDELT tone metrics.
        private static List<GdeltToneMetric> ParseTone(
            string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return [];

            var values = raw
                .Split(',')
                .Select(value => value.Trim())
                .Select(value =>
                    double.TryParse(
                        value,
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out var parsed)
                        ? (double?)parsed
                        : null)
                .ToList();

            if (values.Count < 7 ||
                values.Any(value => value == null ||
                                 !double.IsFinite(value.Value)))
            {
                return [];
            }

            var definitions = new[]
            {
                ("Average tone", values[0]!.Value),
                ("Positive score", values[1]!.Value),
                ("Negative score", values[2]!.Value),
                ("Polarity", values[3]!.Value),
                ("Activity reference density", values[4]!.Value),
                ("Self/group reference density", values[5]!.Value),
                ("Word count", values[6]!.Value)
            };

            return definitions
                .Select(metric => new GdeltToneMetric(
                    metric.Item1,
                    metric.Item2,
                    metric.Item1 == "Word count"
                        ? Math.Round(metric.Item2).ToString(
                            "N0",
                            CultureInfo.InvariantCulture)
                        : metric.Item2.ToString(
                            "F2",
                            CultureInfo.InvariantCulture)))
                .ToList();
        }

        private static string NormaliseText(
            string value)
        {
            return string.Join(
                " ",
                value.Trim()
                    .ToLowerInvariant()
                    .Split(
                        ' ',
                        StringSplitOptions.RemoveEmptyEntries));
        }
    }
}
