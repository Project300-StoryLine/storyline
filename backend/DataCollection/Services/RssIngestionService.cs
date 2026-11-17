using Data;
using Data.Models;
using Microsoft.EntityFrameworkCore;
using System.ServiceModel.Syndication;
using System.Xml;

namespace DataCollection.Services
{
    /// <summary>
    /// Downloads RSS feeds, extracts individual articles and stores
    /// them in the MatchingTestDb database.
    /// </summary>
    public class RssIngestionService
    {
        private static readonly HttpClient HttpClient = new();

        private readonly MatchingTestDbContext _dbContext;

        public RssIngestionService(MatchingTestDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Processes all configured RSS feeds and stores new articles.
        /// </summary>
        public async Task ImportFeedsAsync()
        {
            var feeds = RssFeedConfiguration.GetFeeds();

            Console.WriteLine($"RSS feeds configured: {feeds.Count}");
            Console.WriteLine();

            // Load existing article URLs to prevent duplicate imports.
            var existingUrls = await _dbContext.RssArticles
                .Where(article => article.ArticleUrl != null)
                .Select(article => article.ArticleUrl!)
                .ToListAsync();

            var importedUrls = new HashSet<string>(
                existingUrls,
                StringComparer.OrdinalIgnoreCase);

            int totalImported = 0;
            int totalSkipped = 0;
            int failedFeeds = 0;

            foreach (var feed in feeds)
            {
                Console.WriteLine($"Processing: {feed.SourceName} - {feed.Category}");
                Console.WriteLine($"Feed URL: {feed.FeedUrl}");

                try
                {
                    var articles = await ReadFeedAsync(feed);

                    var newArticles = articles
                        .Where(article =>
                            !string.IsNullOrWhiteSpace(article.ArticleUrl) &&
                            !importedUrls.Contains(article.ArticleUrl))
                        .ToList();

                    int skipped = articles.Count - newArticles.Count;

                    if (newArticles.Count > 0)
                    {
                        _dbContext.RssArticles.AddRange(newArticles);

                        await _dbContext.SaveChangesAsync();

                        // Only mark URLs as imported after a successful save.
                        foreach (var article in newArticles)
                        {
                            importedUrls.Add(article.ArticleUrl!);
                        }
                    }

                    totalImported += newArticles.Count;
                    totalSkipped += skipped;

                    Console.WriteLine($"Articles found: {articles.Count}");
                    Console.WriteLine($"New articles imported: {newArticles.Count}");
                    Console.WriteLine($"Duplicates skipped: {skipped}");
                }
                catch (Exception ex)
                {
                    failedFeeds++;

                    // Detach unsaved articles if the database operation failed.
                    foreach (var entry in _dbContext.ChangeTracker
                        .Entries<RssArticle>()
                        .Where(entry => entry.State == EntityState.Added)
                        .ToList())
                    {
                        entry.State = EntityState.Detached;
                    }

                    Console.WriteLine($"Error processing feed: {ex.Message}");
                }

                Console.WriteLine("----------------------------------------");
            }

            Console.WriteLine();
            Console.WriteLine("RSS ingestion completed.");
            Console.WriteLine($"Feeds processed: {feeds.Count}");
            Console.WriteLine($"Feeds failed: {failedFeeds}");
            Console.WriteLine($"Articles imported: {totalImported}");
            Console.WriteLine($"Duplicates skipped: {totalSkipped}");
        }

        /// <summary>
        /// Downloads and parses an individual RSS feed.
        /// </summary>
        private static async Task<List<RssArticle>> ReadFeedAsync(
            RssFeedConfiguration feed)
        {
            var articles = new List<RssArticle>();

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                feed.FeedUrl);

            request.Headers.UserAgent.ParseAdd("Project300/1.0");
            request.Headers.Accept.ParseAdd("application/rss+xml");
            request.Headers.Accept.ParseAdd("application/atom+xml");

            using var response = await HttpClient.SendAsync(request);

            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync();

            using var reader = XmlReader.Create(stream);

            var syndicationFeed = SyndicationFeed.Load(reader);

            if (syndicationFeed == null)
                return articles;

            foreach (SyndicationItem item in syndicationFeed.Items)
            {
                // Prefer the alternate article link over enclosure links.
                var articleLink = item.Links.FirstOrDefault(
                    link => link.RelationshipType == "alternate")
                    ?? item.Links.FirstOrDefault();

                string? articleUrl = articleLink?.Uri?.ToString();

                if (string.IsNullOrWhiteSpace(articleUrl))
                    continue;

                string? content = item.Content is TextSyndicationContent textContent
                    ? textContent.Text
                    : item.Content?.ToString();

                string? description = item.Summary?.Text;

                string? author = item.Authors
                    .FirstOrDefault()?
                    .Name;

                // Extract an image if the RSS feed provides one as an enclosure.
                string? imageUrl = item.Links
                    .FirstOrDefault(link =>
                        link.RelationshipType == "enclosure" &&
                        link.MediaType?.StartsWith(
                            "image/",
                            StringComparison.OrdinalIgnoreCase) == true)?
                    .Uri?
                    .ToString();

                DateTime? publishedAtUtc =
                    item.PublishDate == DateTimeOffset.MinValue
                        ? null
                        : item.PublishDate.UtcDateTime;

                var article = new RssArticle
                {
                    SourceName = feed.SourceName,
                    FeedUrl = feed.FeedUrl,
                    Title = item.Title?.Text,
                    Description = description,
                    Content = content,
                    ArticleUrl = articleUrl,
                    PublishedAtUtc = publishedAtUtc,
                    Author = author,
                    ImageUrl = imageUrl,
                    RetrievedAtUtc = DateTime.UtcNow
                };

                articles.Add(article);
            }

            return articles;
        }
    }
}
