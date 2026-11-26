using Data.Models;

namespace DataCollection.Services.Matching.Models;

public class RssArticleData
{
    // RSS source information.
    public string? SourceName { get; set; }
    public string? FeedUrl { get; set; }
    public string Category { get; set; } = string.Empty;

    // Article information.
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Content { get; set; }
    public string? ArticleUrl { get; set; }
    public string? Author { get; set; }
    public string? ImageUrl { get; set; }
    public string? Embedding { get; set; }
    public Guid? StoryId { get; set; }
    public Story? Story { get; set; }

    // Article timestamps.
    public DateTime? PublishedAtUtc { get; set; }
    public DateTime RetrievedAtUtc { get; set; }
}
