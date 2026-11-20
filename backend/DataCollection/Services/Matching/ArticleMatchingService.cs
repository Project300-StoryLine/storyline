using DataCollection.Services.Matching.Models;

namespace DataCollection.Services.Matching;

public class ArticleMatchingService
{
    public List<(RssArticleData RssArticle, GkgArticleData GkgRecord, string CanonicalUrl)> FindMatches(
        IEnumerable<RssArticleData> rssArticles,
        IEnumerable<GkgArticleData> gkgRecords)
    {
        // Normalise RSS article URLs.
        var normalisedRss = rssArticles
            .Select(article => new
            {
                Article = article,
                CanonicalUrl = ArticleUrlNormaliser.Normalise(article.ArticleUrl)
            })
            .ToList();

        // Normalise GKG document URLs.
        var normalisedGkg = gkgRecords
            .Select(record => new
            {
                Record = record,
                CanonicalUrl = ArticleUrlNormaliser.Normalise(record.DocumentIdentifier)
            })
            .ToList();

        // Match records using exact canonical URL equality.
        var matches = (
            from rss in normalisedRss
            join gkg in normalisedGkg
                on rss.CanonicalUrl equals gkg.CanonicalUrl
            select (
                RssArticle: rss.Article,
                GkgRecord: gkg.Record,
                CanonicalUrl: rss.CanonicalUrl!
            ))
            .ToList();

        return matches;
    }
}
