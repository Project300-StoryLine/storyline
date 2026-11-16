namespace Data.Models
{
    /// <summary>
    /// Stores an individual GDELT Global Knowledge Graph (GKG) record.
    /// The properties correspond to the 27 fields in the original GKG dataset.
    /// </summary>
    public class GkgRecord
    {
        // Unique identifier assigned to the GKG record.
        public string GkgRecordId { get; set; } = string.Empty;

        // Timestamp associated with the GKG record.
        public DateTime RecordTimestampUtc { get; set; }

        // Identifies the GDELT collection from which the record originated.
        public string? SourceCollectionIdentifier { get; set; }

        // Publisher/domain associated with the record.
        public string? SourceCommonName { get; set; }

        // Original article URL.
        public string? DocumentIdentifier { get; set; }

        // Legacy counts field.
        public string? Counts { get; set; }

        // Version 2 counts field.
        public string? V2Counts { get; set; }

        // Legacy themes field.
        public string? Themes { get; set; }

        // Version 2 themes field.
        public string? V2Themes { get; set; }

        // Legacy locations field.
        public string? Locations { get; set; }

        // Version 2 locations field.
        public string? V2Locations { get; set; }

        // Legacy people field.
        public string? Persons { get; set; }

        // Version 2 people field.
        public string? V2Persons { get; set; }

        // Legacy organisations field.
        public string? Organizations { get; set; }

        // Version 2 organisations field.
        public string? V2Organizations { get; set; }

        // Tone and related sentiment measurements.
        public string? V2Tone { get; set; }

        // Dates identified in the article.
        public string? Dates { get; set; }

        // Global Content Analysis Measures.
        public string? Gcam { get; set; }

        // Main image associated with the article.
        public string? SharingImage { get; set; }

        // Other images associated with the article.
        public string? RelatedImages { get; set; }

        // Social media image embeds.
        public string? SocialImageEmbeds { get; set; }

        // Social media video embeds.
        public string? SocialVideoEmbeds { get; set; }

        // Quotations identified in the article.
        public string? Quotations { get; set; }

        // All names identified in the article.
        public string? AllNames { get; set; }

        // Monetary amounts identified in the article.
        public string? Amounts { get; set; }

        // Translation information, where available.
        public string? TranslationInfo { get; set; }

        // Additional metadata supplied by GDELT.
        public string? Extras { get; set; }
    }
}
