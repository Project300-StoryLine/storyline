namespace StoryLineAPI.Models
{
    public class GdeltSearchRequest
    {
        // Words to look for in the article title
        public string? Keywords { get; set; }

        // persons name, e.g. "Simon Harris"
        public string? Person { get; set; }

        // organisation name, e.g. "European Union"
        public string? Organisation { get; set; }

        // topic chosen from a fixed list, e.g. "Housing"
        // mapped to GDELT theme codes in the service
        public string? Topic { get; set; }

        // source domains to search, e.g. ["rte.ie", "irishtimes.com"]
        // if empty, all of our approved sources are used
        public List<string> Sources { get; set; } = new();

        // Date range. The service rejects ranges longer than MaxDays
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }
    }
}
