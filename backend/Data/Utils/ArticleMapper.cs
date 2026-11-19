using Data.Models;
using Data.Utils;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Data.Utils
{
    public static class ArticleMapper
    {
        /// <summary>
        /// Converts one RSS/GKG match into a unified Article.
        /// Uses the most recent GKG record if multiple records match.
        /// </summary>
        public static Article ToArticle(RssArticleMatch match)
        {
            ArgumentNullException.ThrowIfNull(match);

            if (!match.IsMatched)
            {
                throw new InvalidOperationException(
                    "Cannot create an Article without a matching GKG record."
                );
            }

            var rss = match.RssArticle;

            var gkg = match.GkgRecords
                .OrderByDescending(g => g.RecordTimestampUtc)
                .First();

            return new Article
            {
                // RSS article information.
                Title = rss.Title ?? string.Empty,

                Content = FirstAvailable(
                    rss.Content,
                    rss.Description
                ) ?? string.Empty,

                Link = FirstAvailable(
                    rss.ArticleUrl,
                    gkg.DocumentIdentifier
                ) ?? string.Empty,

                ImageUrl = FirstAvailable(
                    rss.ImageUrl,
                    gkg.SharingImage
                ) ?? string.Empty,

                PubDate = GetPublicationDate(rss, gkg),

                IngestDate = rss.RetrievedAtUtc != default
                    ? rss.RetrievedAtUtc
                    : DateTime.UtcNow,

                Source = FirstAvailable(
                    rss.SourceName,
                    gkg.SourceCommonName
                ) ?? string.Empty,

                // No equivalent category property in these source models.
                Category = string.Empty,

                // GDELT identification and source information.
                RecordTimestampUtc = gkg.RecordTimestampUtc,
                SourceCollectionIdentifier = gkg.SourceCollectionIdentifier,
                SourceCommonName = gkg.SourceCommonName,
                DocumentIdentifier = gkg.DocumentIdentifier,

                // GDELT counts and themes.
                Counts = gkg.Counts,
                V2Themes = gkg.V2Themes,

                // GDELT locations, people and organisations.
                Locations = gkg.Locations,
                V2Persons = gkg.V2Persons,
                V2Organizations = gkg.V2Organizations,

                // GDELT tone, dates and GCAM.
                V2Tone = gkg.V2Tone,
                Dates = gkg.Dates,
                Gcam = gkg.Gcam,

                // GDELT images and associated media.
                SharingImage = gkg.SharingImage,
                RelatedImages = gkg.RelatedImages,
                SocialImageEmbeds = gkg.SocialImageEmbeds,
                SocialVideoEmbeds = gkg.SocialVideoEmbeds,

                // GDELT quotations and additional metadata.
                Quotations = gkg.Quotations,
                AllNames = gkg.AllNames,
                Amounts = gkg.Amounts,
                Extras = gkg.Extras

                // Embedding and StoryId remain unassigned.
            };
        }

        /// <summary>
        /// Converts all matched RSS/GKG pairs into Article objects.
        /// Unmatched RSS articles are excluded.
        /// </summary>
        public static List<Article> ToArticles(
            IEnumerable<RssArticleMatch> matches)
        {
            ArgumentNullException.ThrowIfNull(matches);

            return matches
                .Where(m => m.IsMatched)
                .Select(ToArticle)
                .ToList();
        }

        /// <summary>
        /// Returns the first non-null or non-empty string.
        /// </summary>
        private static string? FirstAvailable(params string?[] values)
        {
            return values.FirstOrDefault(
                value => !string.IsNullOrWhiteSpace(value)
            );
        }

        /// <summary>
        /// Uses RSS publication date, falling back to GKG timestamp.
        /// </summary>
        private static DateTime GetPublicationDate(
            RssArticle rss,
            GkgRecord gkg)
        {
            if (rss.PublishedAtUtc.HasValue)
                return rss.PublishedAtUtc.Value;

            if (gkg.RecordTimestampUtc != default)
                return gkg.RecordTimestampUtc;

            if (rss.RetrievedAtUtc != default)
                return rss.RetrievedAtUtc;

            return DateTime.UtcNow;
        }
    }
}