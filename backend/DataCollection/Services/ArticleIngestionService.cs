using Data;
using Data.Models;
using DataCollection.Services.Matching;
using DataCollection.Services.Matching.Models;
using Microsoft.EntityFrameworkCore;

namespace DataCollection.Services;

/// <summary>
/// Maps matched RSS and GKG records into Article entities
/// and persists new or updated articles.
/// </summary>
public class ArticleIngestionService
{
    private readonly IIngestionDbContext _dbContext;

    public ArticleIngestionService(IIngestionDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// Persists matched articles, updating existing records only
    /// when the incoming GKG record is newer.
    /// </summary>
    public async Task<(int Inserted, int Updated, int Unchanged)> ImportMatchesAsync(
        IEnumerable<(RssArticleData RssArticle, GkgArticleData GkgRecord, string CanonicalUrl)> matches,
        CancellationToken cancellationToken = default)
    {
        // Group matches by canonical URL and select the newest GKG record.
        var latestMatches = matches
            .GroupBy(match => match.CanonicalUrl, StringComparer.OrdinalIgnoreCase)
            .Select(group => group
                .OrderByDescending(match => match.GkgRecord.RecordTimestampUtc)
                .ThenByDescending(match =>
                    match.RssArticle.PublishedAtUtc ?? DateTime.MinValue)
                .First())
            .ToList();

        // Load existing articles so they can be matched by canonical URL.
        var existingArticles = await _dbContext.Articles
            .ToListAsync(cancellationToken);

        var existingArticlesByUrl = existingArticles
            .Select(article => new
            {
                Article = article,
                CanonicalUrl = ArticleUrlNormaliser.Normalise(article.Link)
            })
            .Where(item => !string.IsNullOrWhiteSpace(item.CanonicalUrl))
            .GroupBy(item => item.CanonicalUrl!, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                group => group.Key,
                group => group
                    .OrderByDescending(item => item.Article.RecordTimestampUtc)
                    .First().Article,
                StringComparer.OrdinalIgnoreCase);

        int inserted = 0;
        int updated = 0;
        int unchanged = 0;

        List<Story> dbStories = _dbContext.Stories.Include(s => s.Articles).ToList();

        foreach (var match in latestMatches)
        {
            if (existingArticlesByUrl.TryGetValue(
                match.CanonicalUrl,
                out var existingArticle))
            {
                // Only update an existing article when the GKG record is newer.
                if (match.GkgRecord.RecordTimestampUtc >
                    existingArticle.RecordTimestampUtc)
                {
                    UpdateArticle(existingArticle, match);
                    updated++;
                }
                else
                {
                    unchanged++;
                }
            }
            else
            {
                var article = MapArticle(match);

                //Story Relations 
                
                await StoryService.AddArticleToStories(dbStories, article, _dbContext);

                _dbContext.Articles.Add(article);

                existingArticlesByUrl.Add(
                    match.CanonicalUrl,
                    article);

                inserted++;
            }
        }

        // Persist all new and updated articles.
        await _dbContext.SaveChangesAsync(cancellationToken);

        return (inserted, updated, unchanged);
    }

    /// <summary>
    /// Creates a new Article from a matched RSS/GKG pair.
    /// </summary>
    private static Article MapArticle(
        (RssArticleData RssArticle, GkgArticleData GkgRecord, string CanonicalUrl) match)
    {
        var rss = match.RssArticle;
        var gkg = match.GkgRecord;

        return new Article
        {
            // RSS article information.
            Title = rss.Title ?? string.Empty,
            Content = rss.Content ?? rss.Description ?? string.Empty,
            Link = rss.ArticleUrl ?? match.CanonicalUrl,
            ImageUrl = rss.ImageUrl ?? string.Empty,
            PubDate = rss.PublishedAtUtc ?? rss.RetrievedAtUtc,
            IngestDate = rss.RetrievedAtUtc,
            Source = rss.SourceName ?? string.Empty,
            Category = rss.Category,
            Embedding = rss.Embedding,

            // GKG information.
            RecordTimestampUtc = gkg.RecordTimestampUtc,
            SourceCollectionIdentifier = gkg.SourceCollectionIdentifier,
            SourceCommonName = gkg.SourceCommonName,
            DocumentIdentifier = gkg.DocumentIdentifier,
            Counts = gkg.Counts,
            V2Themes = gkg.V2Themes,
            Locations = gkg.Locations,
            V2Persons = gkg.V2Persons,
            V2Organizations = gkg.V2Organizations,
            V2Tone = gkg.V2Tone,
            Dates = gkg.Dates,
            Gcam = gkg.Gcam,
            SharingImage = gkg.SharingImage,
            RelatedImages = gkg.RelatedImages,
            SocialImageEmbeds = gkg.SocialImageEmbeds,
            SocialVideoEmbeds = gkg.SocialVideoEmbeds,
            Quotations = gkg.Quotations,
            AllNames = gkg.AllNames,
            Amounts = gkg.Amounts,
            Extras = gkg.Extras
        };
    }

    /// <summary>
    /// Updates an existing Article with a newer matched GKG record.
    /// </summary>
    private static void UpdateArticle(
        Article article,
        (RssArticleData RssArticle, GkgArticleData GkgRecord, string CanonicalUrl) match)
    {
        var rss = match.RssArticle;
        var gkg = match.GkgRecord;

        // Update RSS article information.
        article.Title = rss.Title ?? string.Empty;
        article.Content = rss.Content ?? rss.Description ?? string.Empty;
        article.Link = rss.ArticleUrl ?? article.Link;
        article.ImageUrl = rss.ImageUrl ?? string.Empty;
        article.PubDate = rss.PublishedAtUtc ?? rss.RetrievedAtUtc;
        article.IngestDate = rss.RetrievedAtUtc;
        article.Source = rss.SourceName ?? string.Empty;
        article.Category = rss.Category;
        article.Embedding = rss.Embedding;

        // Update GKG information.
        article.RecordTimestampUtc = gkg.RecordTimestampUtc;
        article.SourceCollectionIdentifier = gkg.SourceCollectionIdentifier;
        article.SourceCommonName = gkg.SourceCommonName;
        article.DocumentIdentifier = gkg.DocumentIdentifier;
        article.Counts = gkg.Counts;
        article.V2Themes = gkg.V2Themes;
        article.Locations = gkg.Locations;
        article.V2Persons = gkg.V2Persons;
        article.V2Organizations = gkg.V2Organizations;
        article.V2Tone = gkg.V2Tone;
        article.Dates = gkg.Dates;
        article.Gcam = gkg.Gcam;
        article.SharingImage = gkg.SharingImage;
        article.RelatedImages = gkg.RelatedImages;
        article.SocialImageEmbeds = gkg.SocialImageEmbeds;
        article.SocialVideoEmbeds = gkg.SocialVideoEmbeds;
        article.Quotations = gkg.Quotations;
        article.AllNames = gkg.AllNames;
        article.Amounts = gkg.Amounts;
        article.Extras = gkg.Extras;
    }
}
