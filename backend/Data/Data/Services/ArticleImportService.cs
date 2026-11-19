using Data.Models;
using Data.Utils;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Data.Data.Services
{
    public static class ArticleImportService
    {
        /// <summary>
        /// Matches RSS articles with GKG records, maps them
        /// into Article objects and saves new articles to SQL.
        /// </summary>
        public static async Task<ArticleImportResult> MatchAndSaveAsync(
            DbContext context,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(context);

            // STEP 1: Retrieve source records.
            var gkgRecords = await context.Set<GkgRecord>()
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            var rssArticles = await context.Set<RssArticle>()
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            // STEP 2: Match RSS articles against GKG records.
            var matches = ArticleUrlMatcher.MatchAll(
                gkgRecords,
                rssArticles
            );

            int matchedCount = matches.Count(m => m.IsMatched);

            int unmatchedCount = matches.Count - matchedCount;

            // STEP 3: Convert matched records into unified Articles.
            var articles = ArticleMapper.ToArticles(matches);

            // STEP 4: Retrieve existing article URLs.
            var existingLinks = await context.Set<Article>()
                .AsNoTracking()
                .Select(a => a.Link)
                .ToListAsync(cancellationToken);

            // Normalise existing URLs for duplicate detection.
            var existingUrls = new HashSet<string>(
                StringComparer.Ordinal
            );

            foreach (var link in existingLinks)
            {
                string? normalisedUrl =
                    ArticleUrlMatcher.NormaliseUrl(link);

                if (normalisedUrl != null)
                    existingUrls.Add(normalisedUrl);
            }

            // STEP 5: Filter out existing and duplicate articles.
            var articlesToInsert = new List<Article>();

            foreach (var article in articles)
            {
                string? normalisedUrl =
                    ArticleUrlMatcher.NormaliseUrl(article.Link);

                if (normalisedUrl == null)
                    continue;

                // Add returns false if the URL already exists.
                if (!existingUrls.Add(normalisedUrl))
                    continue;

                articlesToInsert.Add(article);
            }

            // STEP 6: Insert new articles using EF Core.
            const int batchSize = 100;

            for (int i = 0; i < articlesToInsert.Count; i += batchSize)
            {
                var batch = articlesToInsert
                    .Skip(i)
                    .Take(batchSize)
                    .ToList();

                await context.Set<Article>()
                    .AddRangeAsync(batch, cancellationToken);

                await context.SaveChangesAsync(cancellationToken);

                context.ChangeTracker.Clear();

                Console.WriteLine(
                    $"Inserted {Math.Min(i + batchSize, articlesToInsert.Count)} " +
                    $"of {articlesToInsert.Count} articles.");
            }

            // STEP 7: Return import statistics.
            return new ArticleImportResult
            {
                TotalRssArticles = rssArticles.Count,
                MatchedArticles = matchedCount,
                UnmatchedArticles = unmatchedCount,
                ConvertedArticles = articles.Count,
                InsertedArticles = articlesToInsert.Count,
                SkippedDuplicates = articles.Count -
                                    articlesToInsert.Count
            };
        }
    }
}