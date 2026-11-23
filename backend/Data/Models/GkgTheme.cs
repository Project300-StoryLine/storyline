namespace Data.Models
{
    /// <summary>
    /// Represents a GDELT theme and its human-readable description.
    /// Themes are associated with articles through the ArticleThemes entity.
    /// </summary>
    public class GkgTheme
    {
        // Original GDELT theme code, e.g. EPU_POLICY.
        public string Code { get; set; } = string.Empty;

        // Human-readable theme label.
        public string Label { get; set; } = string.Empty;

        // Article associations for this theme.
        public ICollection<ArticleThemes> ArticleThemes { get; set; } = new List<ArticleThemes>();
    }
}
