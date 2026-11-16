namespace DataCollection.Services
{
    // <summary>
    /// Determines which news publishers are included in the GDELT ingestion process.
    /// Add or remove publisher identifiers here when changing the selected sources.
    /// </summary>
    public static class NewsSourceFilter
    {
        // These identifiers are taken from the original NewsFeed project.
        // GDELT may identify a publisher by its domain or its common name.
        private static readonly HashSet<string> AllowedSourceIdentifiers =
            new(StringComparer.OrdinalIgnoreCase)
            {
            // BBC News
            "bbc.co.uk",
            "bbc.com",
            "BBC News",

            // RTÉ News
            "rte.ie",
            "RTÉ News",

            // The Guardian
            "theguardian.com",
            "The Guardian",

            // The Irish Times
            "irishtimes.com",
            "The Irish Times"
            };

        /// <summary>
        /// Returns true when the supplied GDELT publisher identifier
        /// belongs to one of the selected news sources.
        /// </summary>
        public static bool IsAllowedSource(string? sourceCommonName)
        {
            if (string.IsNullOrWhiteSpace(sourceCommonName))
                return false;

            return AllowedSourceIdentifiers.Contains(
                sourceCommonName.Trim());
        }
    }

}
