namespace Data.Models
{
    public class Article
    {
        public Article()
        {
        }

        // Primary article identifier.
        public Guid Id { get; set; } = Guid.NewGuid();

        // RSS article information.
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Link { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public DateTime PubDate { get; set; }
        public DateTime IngestDate { get; set; } = DateTime.UtcNow;
        public string Source { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string? Embedding { get; set; }

        // GDELT GKG identification and source information.
        public DateTime RecordTimestampUtc { get; set; }
        public string? SourceCollectionIdentifier { get; set; }
        public string? SourceCommonName { get; set; }
        public string? DocumentIdentifier { get; set; }

        // GDELT counts and themes.
        public string? Counts { get; set; }
        //public string? V2Counts { get; set; }
        //public string? Themes { get; set; }
        public string? V2Themes { get; set; }

        // GDELT locations, people and organisations.
        public string? Locations { get; set; } // Simpler representation, easier to display.
        //public string? V2Locations { get; set; } // Includes additional geographic information and identifiers.
        //public string? Persons { get; set; } // Simpler list of person names, easier to display.
        public string? V2Persons { get; set; } // Includes identifiers to help distinguish people with the same name.
        // public string? Organizations { get; set; } // Simpler list of organisation names, easier to display.
        public string? V2Organizations { get; set; } // Includes identifiers to help distinguish organisations with the same name.

        // GDELT tone, dates and Global Content Analysis Measures.
        public string? V2Tone { get; set; }
        public string? Dates { get; set; }
        public string? Gcam { get; set; }

        // GDELT images and associated media.
        public string? SharingImage { get; set; }
        public string? RelatedImages { get; set; }
        public string? SocialImageEmbeds { get; set; }
        public string? SocialVideoEmbeds { get; set; }

        // GDELT quotations, names, amounts and additional metadata.
        public string? Quotations { get; set; }
        public string? AllNames { get; set; }
        public string? Amounts { get; set; }
        //public string? TranslationInfo { get; set; }
        public string? Extras { get; set; }

        // Optional relationship with a story.
        public Guid? StoryId { get; set; }
        public Story? Story { get; set; }
    }
}
