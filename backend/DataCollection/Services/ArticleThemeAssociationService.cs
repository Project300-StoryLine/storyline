using Data;
using Data.Models;
using Microsoft.EntityFrameworkCore;

namespace DataCollection.Services;

public class ArticleThemeAssociationService
{
    private const int BatchSize = 500;

    private readonly IIngestionDbContext _dbContext;

    public ArticleThemeAssociationService(IIngestionDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// Populates the ArticleThemes table from existing Article.V2Themes data.
    /// Duplicate theme occurrences within an article are removed, and
    /// existing associations are not inserted again.
    /// </summary>
    public async Task<ThemeAssociationResult> PopulateAssociationsAsync(
        CancellationToken cancellationToken = default)
    {
        Console.WriteLine("Starting article theme association processing.");

        // Load valid theme codes from the reference table.
        var validThemeCodes = await _dbContext.GkgThemes
            .Select(theme => theme.Code)
            .ToHashSetAsync(cancellationToken);

        Console.WriteLine($"Reference themes loaded: {validThemeCodes.Count}");

        // Retrieve articles containing GKG theme data.
        var articles = await _dbContext.Articles
            .Where(article => article.V2Themes != null &&
                             article.V2Themes != string.Empty)
            .Select(article => new ArticleThemeData(
                article.Id,
                article.V2Themes!))
            .ToListAsync(cancellationToken);

        Console.WriteLine($"Articles containing themes: {articles.Count}");

        int associationsCreated = 0;
        int unknownThemeCodes = 0;

        // Process articles in batches to limit database queries and memory use.
        for (int i = 0; i < articles.Count; i += BatchSize)
        {
            var batch = articles
                .Skip(i)
                .Take(BatchSize)
                .ToList();

            var articleIds = batch
                .Select(article => article.Id)
                .ToList();

            // Retrieve existing associations for this batch.
            var existingAssociations = await _dbContext.ArticleThemes
                .Where(association => articleIds.Contains(association.ArticleId))
                .Select(association => new
                {
                    association.ArticleId,
                    association.GkgThemeCode
                })
                .ToListAsync(cancellationToken);

            var existingAssociationSet = existingAssociations
                .Select(association => (
                    association.ArticleId,
                    association.GkgThemeCode))
                .ToHashSet();

            var newAssociations = new List<ArticleThemes>();

            foreach (var article in batch)
            {
                var themeCodes = ExtractThemeCodes(article.V2Themes);

                foreach (var themeCode in themeCodes)
                {
                    // Ignore themes not present in the reference dictionary.
                    if (!validThemeCodes.Contains(themeCode))
                    {
                        unknownThemeCodes++;
                        continue;
                    }

                    // Avoid creating duplicate associations.
                    if (existingAssociationSet.Contains(
                        (article.Id, themeCode)))
                    {
                        continue;
                    }

                    newAssociations.Add(new ArticleThemes
                    {
                        ArticleId = article.Id,
                        GkgThemeCode = themeCode
                    });

                    // Prevent duplicate additions within this processing batch.
                    existingAssociationSet.Add(
                        (article.Id, themeCode));
                }
            }

            if (newAssociations.Count > 0)
            {
                await _dbContext.ArticleThemes.AddRangeAsync(
                    newAssociations,
                    cancellationToken);

                await _dbContext.SaveChangesAsync(cancellationToken);

                associationsCreated += newAssociations.Count;
            }

            Console.WriteLine(
                $"Processed {Math.Min(i + BatchSize, articles.Count)} " +
                $"of {articles.Count} articles. " +
                $"Associations created: {associationsCreated}");
        }

        Console.WriteLine();
        Console.WriteLine("Article theme association processing completed.");
        Console.WriteLine($"Associations created: {associationsCreated}");
        Console.WriteLine($"Unknown theme codes encountered: {unknownThemeCodes}");

        return new ThemeAssociationResult(
            articles.Count,
            associationsCreated,
            unknownThemeCodes);
    }

    /// <summary>
    /// Extracts unique GDELT theme codes from the V2Themes field.
    /// Character offsets are discarded because they are not required
    /// for the ArticleThemes relationship.
    /// </summary>
    private static HashSet<string> ExtractThemeCodes(string v2Themes)
    {
        var themeCodes = new HashSet<string>(
            StringComparer.OrdinalIgnoreCase);

        if (string.IsNullOrWhiteSpace(v2Themes))
        {
            return themeCodes;
        }

        var themeEntries = v2Themes.Split(
            ';',
            StringSplitOptions.RemoveEmptyEntries);

        foreach (var entry in themeEntries)
        {
            var commaIndex = entry.IndexOf(',');

            // Ignore malformed entries.
            if (commaIndex <= 0)
            {
                continue;
            }

            var themeCode = entry[..commaIndex].Trim();

            if (!string.IsNullOrWhiteSpace(themeCode))
            {
                themeCodes.Add(themeCode);
            }
        }

        return themeCodes;
    }

    private record ArticleThemeData(Guid Id, string V2Themes);
}

/// <summary>
/// Summary of the article theme association process.
/// </summary>
public record ThemeAssociationResult(
    int ArticlesProcessed,
    int AssociationsCreated,
    int UnknownThemeCodes);
