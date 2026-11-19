using System.Collections.Generic;
using Data.Models;
namespace Data.Utils
{
    public class RssArticleMatch
    {
        public RssArticle RssArticle { get; set; }

        public IReadOnlyList<GkgRecord> GkgRecords { get; set; }

        public bool IsMatched => GkgRecords.Count > 0;

        public RssArticleMatch(
            RssArticle rssArticle,
            IReadOnlyList<GkgRecord> gkgRecords)
        {
            RssArticle = rssArticle;
            GkgRecords = gkgRecords;
        }
    }
}