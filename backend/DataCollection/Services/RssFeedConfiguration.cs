namespace DataCollection.Services
{
    /// <summary>
    /// Defines an RSS feed and the publisher and category it belongs to.
    /// </summary>
    public class RssFeedConfiguration
    {
        public string SourceName { get; set; }
        public string Category { get; set; }
        public string FeedUrl { get; set; }

        public RssFeedConfiguration(string sourceName, string category, string feedUrl)
        {
            SourceName = sourceName;
            Category = category;
            FeedUrl = feedUrl;
        }

        /// <summary>
        /// Returns the configured RSS feeds used for the matching experiment.
        /// </summary>
        public static List<RssFeedConfiguration> GetFeeds()
        {
            return new List<RssFeedConfiguration>
            {
                // BBC
                new("BBC", "UK", "https://feeds.bbci.co.uk/news/uk/rss.xml"),
                new("BBC", "Politics", "https://feeds.bbci.co.uk/news/politics/rss.xml"),
                new("BBC", "World", "https://feeds.bbci.co.uk/news/world/rss.xml"),

                // The Guardian
                new("The Guardian", "UK", "https://www.theguardian.com/uk/rss"),
                new("The Guardian", "Technology", "https://www.theguardian.com/technology/rss"),

                // Sky News
                new("Sky News", "UK", "https://feeds.skynews.com/feeds/rss/uk.xml"),
                new("Sky News", "World", "https://feeds.skynews.com/feeds/rss/world.xml"),
                new("Sky News", "Politics", "https://feeds.skynews.com/feeds/rss/politics.xml"),

                // The Telegraph
                new("The Telegraph", "UK", "https://www.telegraph.co.uk/rss.xml"),

                // RTÉ News
                new("RTÉ News", "Ireland", "https://www.rte.ie/news/rss/news-headlines.xml"),
                new("RTÉ News", "Business", "https://www.rte.ie/news/rss/business-headlines.xml"),
                new("RTÉ News", "Sport", "https://www.rte.ie/rss/sport.xml"),
                new("RTÉ News", "Entertainment", "https://www.rte.ie/rss/entertainment.xml"),

                // The Journal
                new("The Journal", "Ireland", "https://www.thejournal.ie/feed/"),

                // The 42
                new("The 42", "Ireland", "https://www.the42.ie/feed/"),

                // BreakingNews.ie
                new("BreakingNews.ie", "Ireland", "https://feeds.breakingnews.ie/bntopstories"),

                // Irish Central
                new("Irish Central", "Ireland", "https://feeds.feedburner.com/IrishCentral"),

                // The Irish Times
                new("The Irish Times", "News", "https://www.irishtimes.com/rss/the-irish-times-news-1.1319192"),

                // The Irish Examiner
                new("The Irish Examiner", "Top News", "https://feeds.feedburner.com/ietopstories"),
                new("The Irish Examiner", "Ireland", "https://feeds.feedburner.com/ieireland"),
                new("The Irish Examiner", "Sport", "https://feeds.feedburner.com/iesport"),
                new("The Irish Examiner", "World", "https://feeds.feedburner.com/ieworld"),
                new("The Irish Examiner", "Business", "https://feeds.feedburner.com/iebusiness")
            };
        }
    }
}
