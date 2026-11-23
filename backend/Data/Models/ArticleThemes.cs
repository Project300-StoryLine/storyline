namespace Data.Models
{
    /// <summary>
    /// Represents the many-to-many relationship between an Article
    /// and a GDELT theme.
    /// </summary>
    public class ArticleThemes
    {
        // Foreign key to the associated Article.
        public Guid ArticleId { get; set; }

        // Navigation property to the associated Article.
        public Article Article { get; set; } = null!;

        // Foreign key to the associated GKG theme.
        public string GkgThemeCode { get; set; } = string.Empty;

        // Navigation property to the associated GKG theme.
        public GkgTheme GkgTheme { get; set; } = null!;
    }
}
