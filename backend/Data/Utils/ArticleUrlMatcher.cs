using Data.Models;
using Data.Utils;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Data.Utils
{
    public static class ArticleUrlMatcher
    {
        private static readonly HashSet<string> TrackingParameters =
            new(StringComparer.OrdinalIgnoreCase)
            {
                "fbclid",
                "gclid",
                "dclid",
                "msclkid",
                "mc_cid",
                "mc_eid"
            };

        /// <summary>
        /// Matches every RSS article against the available GKG records.
        /// Returns one result per RSS article, including unmatched articles.
        /// </summary>
        public static List<RssArticleMatch> MatchAll(
            IEnumerable<GkgRecord> gkgRecords,
            IEnumerable<RssArticle> rssArticles)
        {
            ArgumentNullException.ThrowIfNull(gkgRecords);
            ArgumentNullException.ThrowIfNull(rssArticles);

            // Create an index of GKG records using their normalised URLs.
            var gkgUrlIndex = new Dictionary<string, List<GkgRecord>>(
                StringComparer.Ordinal);

            foreach (var gkgRecord in gkgRecords)
            {
                string? url = NormaliseUrl(gkgRecord.DocumentIdentifier);

                if (url == null)
                    continue;

                if (!gkgUrlIndex.TryGetValue(url, out var records))
                {
                    records = new List<GkgRecord>();
                    gkgUrlIndex[url] = records;
                }

                records.Add(gkgRecord);
            }

            // Match every RSS article against the GKG index.
            var results = new List<RssArticleMatch>();

            foreach (var rssArticle in rssArticles)
            {
                string? url = NormaliseUrl(rssArticle.ArticleUrl);

                if (url != null &&
                    gkgUrlIndex.TryGetValue(url, out var matchingRecords))
                {
                    results.Add(new RssArticleMatch(
                        rssArticle,
                        matchingRecords
                    ));
                }
                else
                {
                    results.Add(new RssArticleMatch(
                        rssArticle,
                        Array.Empty<GkgRecord>()
                    ));
                }
            }

            return results;
        }

        /// <summary>
        /// Normalises a URL into a consistent format for comparison.
        /// Returns null if the URL is invalid.
        /// </summary>
        public static string? NormaliseUrl(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return null;

            url = url.Trim();

            // Add a scheme if one is missing.
            if (url.StartsWith("//", StringComparison.Ordinal))
                url = "https:" + url;
            else if (!url.Contains("://", StringComparison.Ordinal))
                url = "https://" + url;

            if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? uri))
                return null;

            if (uri.Scheme != Uri.UriSchemeHttp &&
                uri.Scheme != Uri.UriSchemeHttps)
                return null;

            // Normalise hostname.
            string host = uri.IdnHost.ToLowerInvariant().TrimEnd('.');

            // Remove www.
            if (host.StartsWith("www.", StringComparison.Ordinal))
                host = host[4..];

            // Preserve non-default ports.
            if (!uri.IsDefaultPort)
                host += ":" + uri.Port;

            // Normalise path while preserving its casing.
            string path = "/" +
                uri.GetComponents(
                    UriComponents.Path,
                    UriFormat.UriEscaped
                ).TrimEnd('/');

            // Root URLs should retain a single slash.
            if (path.Length == 0)
                path = "/";

            // Extract query parameters.
            var queryParameters = uri.Query
                .TrimStart('?')
                .Split('&', StringSplitOptions.RemoveEmptyEntries)
                .Select(parameter =>
                {
                    int separator = parameter.IndexOf('=');

                    string key = separator >= 0
                        ? parameter[..separator]
                        : parameter;

                    string value = separator >= 0
                        ? parameter[(separator + 1)..]
                        : "";

                    key = Uri.UnescapeDataString(key.Replace("+", " "));
                    value = Uri.UnescapeDataString(value.Replace("+", " "));

                    return new
                    {
                        Key = key,
                        Value = value,
                        HasEquals = separator >= 0
                    };
                })
                // Remove tracking parameters.
                .Where(p =>
                    !p.Key.StartsWith(
                        "utm_",
                        StringComparison.OrdinalIgnoreCase
                    ) &&
                    !TrackingParameters.Contains(p.Key)
                )
                // Sort remaining parameters consistently.
                .OrderBy(
                    p => p.Key,
                    StringComparer.OrdinalIgnoreCase
                )
                .ThenBy(
                    p => p.Value,
                    StringComparer.Ordinal
                )
                .Select(p =>
                    Uri.EscapeDataString(p.Key) +
                    (p.HasEquals
                        ? "=" + Uri.EscapeDataString(p.Value)
                        : "")
                );

            string query = string.Join("&", queryParameters);

            // Return a comparison key rather than a navigable URL.
            return host + path +
                (query.Length > 0 ? "?" + query : "");
        }

        
    }
}