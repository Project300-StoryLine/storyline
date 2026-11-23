namespace StoryLineAPI.Models
{
    public class GdeltArticle
    {
        public string Title { get; set; } = "";
        public string Url { get; set; } = "";
        public string? ImageUrl { get; set; }   
        public string SourceName { get; set; } = "";
        public DateTime PublishedAt { get; set; }
        public List<string> People { get; set; } = new();
        public List<string> Organisations { get; set; } = new();
        public double Tone { get; set; }
    }
}
