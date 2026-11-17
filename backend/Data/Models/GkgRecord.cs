namespace Data.Models
{
    /// <summary>
    /// Stores an individual GDELT Global Knowledge Graph (GKG) record.
    /// Each property represents one of the selected fields from the original
    /// 27-field GKG dataset.
    /// </summary>
    public class GkgRecord
    {
        // Unique identifier assigned by GDELT to this GKG record.
        public string GkgRecordId { get; set; } = string.Empty;

        // Date and time associated with the GKG record, parsed from the
        // dataset's DATE field.
        public DateTime RecordTimestampUtc { get; set; }

        // Numeric identifier specifying the type of GDELT source collection:
        // 1 = WEB (open web sources)
        // 2 = CITATIONONLY (print, broadcast or other offline sources)
        // 3 = CORE (CORE archive)
        // 4 = DTIC (DTIC archive)
        // 5 = JSTOR (JSTOR archive)
        // 6 = NONTEXTUALSOURCE (non-textual sources, such as television broadcasts).
        public string? SourceCollectionIdentifier { get; set; }

        // Common name or domain of the news source that published the article.
        public string? SourceCommonName { get; set; }

        // URL identifying the original article analysed by GDELT.
        public string? DocumentIdentifier { get; set; }

        // Counts of detected themes, people, organisations and locations.
        // Contains the legacy GDELT count format, including the number of
        // occurrences and the associated item.
        public string? Counts { get; set; }

        // Themes detected in the article, represented by GDELT theme codes.
        // Uses the V2 format, with themes separated by semicolons and
        // additional information such as character offsets where supplied.
        public string? V2Themes { get; set; }

        // Geographic locations detected in the article, including information
        // such as location name, country name, country code, administrative
        // division codes and geographic coordinates where available.
        public string? Locations { get; set; }

        // Person names detected in the article, with character offsets
        // indicating their positions in the article text where supplied.
        public string? V2Persons { get; set; }

        // Organisation names detected in the article, with character offsets
        // indicating their positions in the article text where supplied.
        public string? V2Organizations { get; set; }

        // Tone and sentiment measurements associated with the article.
        // Includes overall tone, positive and negative scores, polarity,
        // activity references and self/group references.
        public string? V2Tone { get; set; }

        // Dates detected in the article, including the extracted date
        // components and associated character offsets where supplied.
        public string? Dates { get; set; }

        // Global Content Analysis Measures (GCAM): a collection of coded
        // numerical measurements describing linguistic and thematic
        // characteristics of the article.
        public string? Gcam { get; set; }

        // URL of the primary image associated with the article, typically
        // the image used when sharing or previewing the article.
        public string? SharingImage { get; set; }

        // URLs of additional images associated with the article.
        public string? RelatedImages { get; set; }

        // Image URLs or embed information for images detected in the
        // article's social media content.
        public string? SocialImageEmbeds { get; set; }

        // Video URLs or embed information for videos detected in the
        // article's social media content.
        public string? SocialVideoEmbeds { get; set; }

        // Quotations extracted from the article, including the quotation text
        // and associated character offsets and metadata where supplied.
        public string? Quotations { get; set; }

        // Names of people, organisations, locations and other named entities
        // detected in the article, with character offsets where supplied.
        // Can include repeated occurrences of the same name.
        public string? AllNames { get; set; }

        // Numerical amounts detected in the article, including the extracted
        // value, surrounding contextual text and character offset where supplied.
        // Example: 50 For 80 Against
        public string? Amounts { get; set; }

        // Additional article metadata supplied by GDELT, including
        // page links, author, publication timestamp and page title.
        public string? Extras { get; set; }
    }
}
