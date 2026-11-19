namespace Data.Models
{
    public class ArticleImportResult
    {
        public int TotalRssArticles { get; set; }

        public int MatchedArticles { get; set; }

        public int UnmatchedArticles { get; set; }

        public int ConvertedArticles { get; set; }

        public int InsertedArticles { get; set; }

        public int SkippedDuplicates { get; set; }
    }
}