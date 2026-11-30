using Data;
using Data.Models;
using DataCollection.Services.Matching.Models;
using DataCollection.Services.StoryServices;
using System.ServiceModel.Syndication;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace DataCollection.Services
{
    /// <summary>
    /// Downloads RSS feeds, extracts individual articles and
    /// returns them as processing DTOs for the matching pipeline.
    /// </summary>
    public class RssIngestionService
    {
        private static readonly HttpClient HttpClient = new();

        /// <summary>
        /// Processes all configured RSS feeds and returns new articles.
        /// </summary>
        public async Task<List<RssArticleData>> ImportFeedsAsync()
        {
            var feeds = RssFeedConfiguration.GetFeeds();

            Console.WriteLine($"RSS feeds configured: {feeds.Count}");
            Console.WriteLine();

            // Track URLs to prevent duplicate articles across feeds.
            var importedUrls = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            var collectedArticles = new List<RssArticleData>();

            int totalCollected = 0;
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
                            importedUrls.Add(article.ArticleUrl))
                        .ToList();

                    int skipped = articles.Count - newArticles.Count;

                    collectedArticles.AddRange(newArticles);

                    totalCollected += newArticles.Count;
                    totalSkipped += skipped;

                    Console.WriteLine($"Articles found: {articles.Count}");
                    Console.WriteLine($"New articles collected: {newArticles.Count}");
                    Console.WriteLine($"Duplicates skipped: {skipped}");
                }
                catch (Exception ex)
                {
                    failedFeeds++;

                    Console.WriteLine($"Error processing feed: {ex.Message}");
                }

                Console.WriteLine("----------------------------------------");
            }

            Console.WriteLine();
            Console.WriteLine("RSS ingestion completed.");
            Console.WriteLine($"Feeds processed: {feeds.Count}");
            Console.WriteLine($"Feeds failed: {failedFeeds}");
            Console.WriteLine($"Articles collected: {totalCollected}");
            Console.WriteLine($"Duplicates skipped: {totalSkipped}");

            return collectedArticles;
        }

        /// <summary>
        /// Downloads and parses an individual RSS feed.
        /// </summary>
        private static async Task<List<RssArticleData>> ReadFeedAsync(
            RssFeedConfiguration feed)
        {
            var articles = new List<RssArticleData>();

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

            using var embeddingService = new EmbeddingService();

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
                string? imageUrl = GetImageUrl(item);

                DateTime? publishedAtUtc =
                    item.PublishDate == DateTimeOffset.MinValue
                        ? null
                        : item.PublishDate.UtcDateTime;

                string articleText = $"{item.Title?.Text} {item.Summary?.Text}";
                float[] embeddingVector = embeddingService.GetEmbedding(articleText);
                string embeddingString = JsonSerializer.Serialize(embeddingVector);

                var article = new RssArticleData
                {
                    SourceName = feed.SourceName,
                    FeedUrl = feed.FeedUrl,
                    Category = feed.Category,
                    Title = item.Title?.Text,
                    Description = description,
                    Content = content,
                    ArticleUrl = articleUrl,
                    PublishedAtUtc = publishedAtUtc,
                    Author = author,
                    ImageUrl = imageUrl,
                    Embedding = embeddingString,
                    RetrievedAtUtc = DateTime.UtcNow,

                };


                articles.Add(article);
            }

            return articles;
        }

        private static string? GetImageUrl(SyndicationItem item)
        {
            // 1. Standard RSS enclosure
            string? imageUrl = item.Links
                .FirstOrDefault(link =>
                    link.RelationshipType == "enclosure" &&
                    link.MediaType?.StartsWith(
                        "image/",
                        StringComparison.OrdinalIgnoreCase) == true)?
                .Uri?
                .ToString();

            if (IsValidImageUrl(imageUrl))
                return imageUrl;

            // 2. Media RSS
            XNamespace media = "http://search.yahoo.com/mrss/";

            var candidates = new List<ImageCandidate>();

            foreach (var extension in item.ElementExtensions)
            {
                // Only inspect relevant Media RSS elements.
                if (extension.OuterNamespace != media.NamespaceName ||
                    (extension.OuterName != "content" &&
                     extension.OuterName != "thumbnail" &&
                     extension.OuterName != "group"))
                {
                    continue;
                }

                try
                {
                    using var reader = extension.GetReader();

                    XElement element = XElement.Load(reader.ReadSubtree());

                    // Direct media:content or media:thumbnail.
                    if (element.Name == media + "content" ||
                        element.Name == media + "thumbnail")
                    {
                        AddImageCandidate(element, media, candidates);
                    }

                    // Nested media:content and media:thumbnail inside media:group.
                    else if (element.Name == media + "group")
                    {
                        foreach (var child in element.Elements())
                        {
                            if (child.Name == media + "content" ||
                                child.Name == media + "thumbnail")
                            {
                                AddImageCandidate(child, media, candidates);
                            }
                        }
                    }
                }
                catch (XmlException)
                {
                    // Skip malformed Media RSS extensions.
                }
                catch (InvalidOperationException)
                {
                    // Skip extensions that cannot be read correctly.
                }
            }

            // Prefer explicitly identified images, then content over thumbnails,
            // then higher resolution when dimensions are available.
            return candidates
                .OrderByDescending(candidate => candidate.IsExplicitImage)
                .ThenByDescending(candidate => candidate.IsContent)
                .ThenByDescending(candidate => candidate.PixelArea)
                .Select(candidate => candidate.Url)
                .FirstOrDefault();
        }

        private static void AddImageCandidate(
            XElement element,
            XNamespace media,
            List<ImageCandidate> candidates)
        {
            string? url = (string?)element.Attribute("url");

            if (!IsValidImageUrl(url))
                return;

            string? medium = (string?)element.Attribute("medium");
            string? type = (string?)element.Attribute("type");

            // Exclude elements explicitly identified as non-image media.
            if (medium != null &&
                !medium.Equals("image", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (type != null &&
                !type.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            bool isContent = element.Name == media + "content";

            bool isExplicitImage =
                medium?.Equals("image", StringComparison.OrdinalIgnoreCase) == true ||
                type?.StartsWith("image/", StringComparison.OrdinalIgnoreCase) == true;

            int width = ParseDimension((string?)element.Attribute("width"));
            int height = ParseDimension((string?)element.Attribute("height"));

            candidates.Add(new ImageCandidate(
                url!,
                isContent,
                isExplicitImage,
                (long)width * height));
        }

        private static bool IsValidImageUrl(string? url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out Uri? uri) &&
                   (uri.Scheme == Uri.UriSchemeHttp ||
                    uri.Scheme == Uri.UriSchemeHttps);
        }

        private static int ParseDimension(string? value)
        {
            return int.TryParse(value, out int dimension) && dimension > 0
                ? dimension
                : 0;
        }

        private sealed record ImageCandidate(
            string Url,
            bool IsContent,
            bool IsExplicitImage,
            long PixelArea);
    }

}
