namespace StoryLineAPI.Models
{
    // The full response sent back to the frontend
    public class GdeltSearchResult
    {
        public List<GdeltArticle> Results { get; set; } = new();
        public int Count { get; set; }

        // How much data BigQuery scanned, so we can show it and track usage
        public long BytesProcessed { get; set; }
    }
}