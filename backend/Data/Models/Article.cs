using System.Text.Json.Serialization;

namespace Data.Models
{
    /// <summary>
    /// Represents a news article enriched with metadata from the GDELT
    /// Global Knowledge Graph (GKG).
    ///
    /// RSS provides the article's title, content, URL, publication details
    /// and source information. GDELT GKG provides additional metadata such
    /// as themes, entities, locations, tone, quotations and other analysis.
    ///
    /// RSS and GKG records are matched using their canonicalised article URLs.
    /// The resulting data is stored together in a single Article record.
    /// </summary>
    public class Article
    {
        // Primary article identifier.
        public Guid Id { get; set; } = Guid.NewGuid();

        // --------------------------------------------------
        // RSS article information
        // --------------------------------------------------

        // Title of the article as provided by the RSS feed.
        public string Title { get; set; } = string.Empty;

        // Article content or description provided by the RSS feed.
        public string Content { get; set; } = string.Empty;

        // Original article URL provided by the RSS feed.
        public string Link { get; set; } = string.Empty;

        // URL of the article's associated image, if provided by the RSS feed.
        public string ImageUrl { get; set; } = string.Empty;

        // Publication date and time reported by the RSS feed.
        public DateTime PubDate { get; set; }

        // Date and time the article was collected by the ingestion system.
        public DateTime IngestDate { get; set; } = DateTime.UtcNow;

        // Name of the news source associated with the RSS feed.
        public string Source { get; set; } = string.Empty;

        // Category assigned to the article by the RSS feed.
        public string Category { get; set; } = string.Empty;

        // Vector embedding representation of the article, reserved for
        // future semantic similarity and search functionality.
        [JsonIgnore]
        public string? Embedding { get; set; }

        // --------------------------------------------------
        // GDELT GKG identification and source information
        // --------------------------------------------------

        // Date and time associated with the GKG record.
        public DateTime RecordTimestampUtc { get; set; }

        // Numeric identifier specifying the GDELT source collection.
        // 1 = WEB, 2 = CITATIONONLY, 3 = CORE, 4 = DTIC,
        // 5 = JSTOR, 6 = NONTEXTUALSOURCE.
        public string? SourceCollectionIdentifier { get; set; }

        // Common name or domain of the news source identified by GDELT.
        public string? SourceCommonName { get; set; }

        // Original URL of the article analysed by GDELT.
        public string? DocumentIdentifier { get; set; }

        // --------------------------------------------------
        // GDELT counts and themes
        // --------------------------------------------------

        // Contains GDELT-extracted event data, including event types, associated
        // quantities, contextual descriptions and geographical information. This data
        // can be parsed to identify reported events, their locations and associated
        // details, enabling event classification, geographical mapping, trend analysis
        // and the identification of developing situations.
        public string? Counts { get; set; }

        // Themes associated with this article.
        // Provides a relational association with the GkgTheme reference table.
        public ICollection<ArticleThemes> Themes { get; set; } = new List<ArticleThemes>();

        // Themes detected in the article, represented by GDELT theme codes.
        // Uses the V2 format, with themes separated by semicolons and
        // additional information such as character offsets where supplied.
        public string? V2Themes { get; set; }

        // --------------------------------------------------
        // GDELT locations, people and organisations
        // --------------------------------------------------

        // Geographic locations detected in the article, potentially including
        // location names, country information, administrative divisions,
        // country codes and geographic coordinates.
        public string? Locations { get; set; }

        // Person names detected in the article, including character offsets
        // and additional identifiers where supplied.
        public string? V2Persons { get; set; }

        // Organisation names detected in the article, including character
        // offsets and additional identifiers where supplied.
        public string? V2Organizations { get; set; }

        // --------------------------------------------------
        // GDELT tone, dates and linguistic analysis
        // --------------------------------------------------

        // Tone and sentiment measurements associated with the article.
        // May include overall tone, positive and negative scores,
        // polarity, activity references and self/group references.
        public string? V2Tone { get; set; }

        // Dates detected within the article, including extracted date
        // components and associated character offsets where supplied.
        public string? Dates { get; set; }

        // Global Content Analysis Measures (GCAM): coded numerical
        // measurements describing linguistic and thematic characteristics
        // of the article.
        public string? Gcam { get; set; }

        // --------------------------------------------------
        // GDELT images and associated media
        // --------------------------------------------------

        // URL of the primary image associated with the article, typically
        // used when the article is shared or previewed.
        public string? SharingImage { get; set; }

        // URLs of additional images associated with the article.
        public string? RelatedImages { get; set; }

        // Image URLs or embed information for images detected in the
        // article's social media content.
        public string? SocialImageEmbeds { get; set; }

        // Video URLs or embed information for videos detected in the
        // article's social media content.
        public string? SocialVideoEmbeds { get; set; }

        // --------------------------------------------------
        // GDELT quotations, names, amounts and additional metadata
        // --------------------------------------------------

        // Quotations extracted from the article, potentially including
        // quotation text, character offsets and additional metadata.
        public string? Quotations { get; set; }

        // People, organisations, locations and other named entities
        // detected in the article, including character offsets where
        // supplied. May contain repeated occurrences of the same name.
        public string? AllNames { get; set; }

        // Numerical amounts detected in the article, potentially including
        // the extracted value, surrounding context and character offsets.
        // Example: 50 For 80 Against
        public string? Amounts { get; set; }

        // Additional metadata supplied by GDELT, potentially including
        // page links, author information, publication timestamps
        // and page titles.
        public string? Extras { get; set; }

        // --------------------------------------------------
        // Story relationship
        // --------------------------------------------------

        // Identifier of the Story this article is associated with, if any.
        // Allows multiple articles from different sources to be grouped
        // under a single story.
        public Guid? StoryId { get; set; }

        // Navigation property to the associated Story.
        public Story? Story { get; set; }
    }
}