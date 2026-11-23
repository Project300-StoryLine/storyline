using Data.Models;

namespace DataCollection.Services.Matching.Models;

public class GkgIngestionResult
{
    public required IngestionFile Manifest { get; init; }

    public List<GkgArticleData> Articles { get; init; } = [];

    public bool WasSkipped { get; init; }
}
