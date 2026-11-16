namespace Data.Models
{
    /// <summary>
    /// Stores an individual article retrieved from an RSS feed.
    /// RSS records are stored independently of GKG records while
    /// the article-matching logic is being investigated.
    /// </summary>
    public class RssArticle
    {
        // Database-generated identifier.
        public long Id { get; set; }

        // Name of the publisher or news source.
        public string? SourceName { get; set; }

        // URL of the RSS feed from which the article was retrieved.
        public string? FeedUrl { get; set; }

        // Article headline.
        public string? Title { get; set; }

        // Article summary or description supplied by the feed.
        public string? Description { get; set; }

        // Full article content, if supplied by the feed.
        public string? Content { get; set; }

        // Original article URL supplied by the RSS feed.
        public string? ArticleUrl { get; set; }

        // Publication date supplied by the RSS feed.
        public DateTime? PublishedAtUtc { get; set; }

        // Article author, if supplied.
        public string? Author { get; set; }

        // Article image URL, if supplied.
        public string? ImageUrl { get; set; }

        // Date and time the article was retrieved and stored.
        public DateTime RetrievedAtUtc { get; set; }
    }
}
