using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    public class Article
    {
        public Article()
        {

        }
        
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; }
        public string Content { get; set; }
        public string Url { get; set; }
        public string ImageUrl { get; set; }
        public DateTime PubDate { get; set; }
        public DateTime IngestDate { get; set; } = DateTime.UtcNow;
        public string? Embedding { get; set; }

        public Guid? StoryId { get; set; }
        public Story? Story { get; set; }
        public Guid FeedId { get; set; }
        public Feed Feed { get; set; }
        public Guid SourceId { get; set; }
        public Source Source { get; set; }

    }
}
