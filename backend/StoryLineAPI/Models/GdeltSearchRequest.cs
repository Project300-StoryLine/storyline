namespace StoryLineAPI.Models
{
    public class GdeltSearchRequest
    {
        // Words to look for in the article title
        public string? Keywords { get; set; }

        public string? Person { get; set; }

        public string? Organisation { get; set; }

        public string? Topic { get; set; }

        // source domains to search, eg. "rte.ie", "irishtimes.com"
        // if empty, all of our approved sources are used
        public List<string> Sources { get; set; } = new();

        // Date range. The service rejects ranges longer than MaxDays
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }
    }
}
