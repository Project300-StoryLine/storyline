using Data;
using Data.Models;
using Microsoft.EntityFrameworkCore;

namespace DataCollection.Services.Matching;

/// <summary>
/// Coordinates RSS ingestion, GKG ingestion, article matching
/// and final Article persistence.
/// </summary>
public class ArticleMatchingPipeline
{
    private readonly IIngestionDbContext _dbContext;
    private readonly RssIngestionService _rssIngestionService;
    private readonly GkgIngestionService _gkgIngestionService;
    private readonly ArticleMatchingService _matchingService;
    private readonly ArticleIngestionService _articleIngestionService;

    public ArticleMatchingPipeline(
        IIngestionDbContext dbContext,
        RssIngestionService rssIngestionService,
        GkgIngestionService gkgIngestionService,
        ArticleMatchingService matchingService,
        ArticleIngestionService articleIngestionService)
    {
        _dbContext = dbContext;
        _rssIngestionService = rssIngestionService;
        _gkgIngestionService = gkgIngestionService;
        _matchingService = matchingService;
        _articleIngestionService = articleIngestionService;
    }

    /// <summary>
    /// Downloads RSS articles once, then processes each eligible GKG file.
    /// Each GKG file has its own Article persistence transaction.
    /// </summary>
    public async Task RunAsync(
        IEnumerable<string> gkgFilePaths,
        CancellationToken cancellationToken = default)
    {
        Console.WriteLine();
        Console.WriteLine("===========================================");
        Console.WriteLine("ARTICLE MATCHING PIPELINE");
        Console.WriteLine("===========================================");

        // Collect RSS articles once for this pipeline run.
        Console.WriteLine();
        Console.WriteLine("Starting RSS ingestion...");

        var rssArticles = await _rssIngestionService.ImportFeedsAsync();

        Console.WriteLine();
        Console.WriteLine($"RSS articles available for matching: {rssArticles.Count}");

        int filesProcessed = 0;
        int filesSkipped = 0;
        int filesFailed = 0;
        int totalInserted = 0;
        int totalUpdated = 0;
        int totalUnchanged = 0;

        foreach (var filePath in gkgFilePaths)
        {
            cancellationToken.ThrowIfCancellationRequested();

            Console.WriteLine();
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine($"Processing GKG file: {Path.GetFileName(filePath)}");
            Console.WriteLine("-------------------------------------------");

            try
            {
                // Parse the GKG file and obtain its manifest.
                var gkgResult = await _gkgIngestionService.ImportFileAsync(
                    filePath,
                    cancellationToken);

                // Skip files that have already completed successfully.
                if (gkgResult.WasSkipped)
                {
                    Console.WriteLine("File already completed. Skipping.");
                    filesSkipped++;
                    continue;
                }

                Console.WriteLine($"GKG records accepted: {gkgResult.Articles.Count}");

                // Match RSS and GKG records using canonical URLs.
                var matches = _matchingService.FindMatches(
                    rssArticles,
                    gkgResult.Articles);

                Console.WriteLine($"Matching records found: {matches.Count}");

                // Persist Articles and mark the manifest Completed
                // within the same database transaction.
                var manifest = gkgResult.Manifest;

                try
                {
                    await using var transaction =
                        await _dbContext.Database.BeginTransactionAsync(
                            cancellationToken);

                    var result = await _articleIngestionService.ImportMatchesAsync(
                        matches,
                        cancellationToken);

                    // Update the manifest only after Article persistence succeeds.
                    manifest.RecordsImported = result.Inserted + result.Updated;
                    manifest.Status = "Completed";
                    manifest.ErrorMessage = null;
                    manifest.CompletedAtUtc = DateTime.UtcNow;

                    if (manifest.StartedAtUtc.HasValue)
                    {
                        manifest.ProcessingDurationSeconds =
                            (manifest.CompletedAtUtc.Value -
                             manifest.StartedAtUtc.Value).TotalSeconds;
                    }

                    await _dbContext.SaveChangesAsync(cancellationToken);

                    // Commit Articles and manifest completion together.
                    await transaction.CommitAsync(cancellationToken);

                    Console.WriteLine();
                    Console.WriteLine("GKG file completed successfully.");
                    Console.WriteLine($"Articles inserted: {result.Inserted}");
                    Console.WriteLine($"Articles updated: {result.Updated}");
                    Console.WriteLine($"Articles unchanged: {result.Unchanged}");

                    totalInserted += result.Inserted;
                    totalUpdated += result.Updated;
                    totalUnchanged += result.Unchanged;
                    filesProcessed++;
                }
                catch (Exception ex)
                {
                    // The transaction is disposed and rolled back before
                    // recording the failed manifest status.
                    await MarkFileAsFailedAsync(manifest, ex);

                    throw;
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Pipeline cancelled.");
                throw;
            }
            catch (Exception ex)
            {
                filesFailed++;

                Console.WriteLine($"Failed to process GKG file: {ex.Message}");
                Console.WriteLine("Continuing with the next GKG file.");
            }
        }

        Console.WriteLine();
        Console.WriteLine("===========================================");
        Console.WriteLine("PIPELINE SUMMARY");
        Console.WriteLine("===========================================");
        Console.WriteLine($"GKG files completed: {filesProcessed}");
        Console.WriteLine($"GKG files skipped: {filesSkipped}");
        Console.WriteLine($"GKG files failed: {filesFailed}");
        Console.WriteLine($"Articles inserted: {totalInserted}");
        Console.WriteLine($"Articles updated: {totalUpdated}");
        Console.WriteLine($"Articles unchanged: {totalUnchanged}");
        Console.WriteLine("===========================================");
    }

    /// <summary>
    /// Marks a failed GKG file and saves its failure information.
    /// </summary>
    private async Task MarkFileAsFailedAsync(
        IngestionFile manifest,
        Exception exception)
    {
        // Detach Article entities so a failed SaveChanges operation
        // cannot accidentally retry their inserts or updates.
        foreach (var entry in _dbContext.ChangeTracker
            .Entries<Article>()
            .ToList())
        {
            entry.State = EntityState.Detached;
        }

        manifest.Status = "Failed";
        manifest.RecordsImported = 0;
        manifest.ErrorMessage = exception.Message.Length > 4000
            ? exception.Message[..4000]
            : exception.Message;
        manifest.CompletedAtUtc = DateTime.UtcNow;

        if (manifest.StartedAtUtc.HasValue)
        {
            manifest.ProcessingDurationSeconds =
                (manifest.CompletedAtUtc.Value -
                 manifest.StartedAtUtc.Value).TotalSeconds;
        }

        // Use CancellationToken.None because we still want to record
        // the failure when the original operation was cancelled.
        try
        {
            await _dbContext.SaveChangesAsync(CancellationToken.None);
        }
        catch (Exception saveException)
        {
            Console.WriteLine(
                $"Could not save manifest failure status: {saveException.Message}");
        }
    }
}
