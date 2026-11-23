namespace DataCollection.Services.Matching.Models;

public class GkgArticleData
{
    // GKG record information.
    public DateTime RecordTimestampUtc { get; set; }
    public string? SourceCollectionIdentifier { get; set; }
    public string? SourceCommonName { get; set; }
    public string? DocumentIdentifier { get; set; }

    // GKG content fields.
    public string? Counts { get; set; }
    public string? V2Themes { get; set; }
    public string? Locations { get; set; }
    public string? V2Persons { get; set; }
    public string? V2Organizations { get; set; }
    public string? V2Tone { get; set; }
    public string? Dates { get; set; }
    public string? Gcam { get; set; }
    public string? SharingImage { get; set; }
    public string? RelatedImages { get; set; }
    public string? SocialImageEmbeds { get; set; }
    public string? SocialVideoEmbeds { get; set; }
    public string? Quotations { get; set; }
    public string? AllNames { get; set; }
    public string? Amounts { get; set; }
    public string? Extras { get; set; }
}
