using System.Diagnostics;
using System.Globalization;
using Data;
using Data.Models;
using DataCollection.Services.Matching.Models;
using Microsoft.EntityFrameworkCore;

namespace DataCollection.Services
{
    /// <summary>
    /// Reads GDELT GKG dataset files, converts accepted records into
    /// processing DTOs and tracks file ingestion through the manifest.
    /// </summary>
    public class GkgIngestionService
    {
        // GKG source records contain 27 tab-separated fields.
        private const int ExpectedFieldCount = 27;

        private readonly IIngestionDbContext _db;

        public GkgIngestionService(IIngestionDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Processes a GKG file and returns its accepted records as DTOs.
        /// Completed files are skipped entirely.
        /// </summary>
        public async Task<GkgIngestionResult> ImportFileAsync(
            string filePath,
            CancellationToken cancellationToken = default)
        {
            // Resolve the source path and confirm that the file exists.
            filePath = Path.GetFullPath(filePath);

            if (!File.Exists(filePath))
                throw new FileNotFoundException("GKG source file not found.", filePath);

            var fileName = Path.GetFileName(filePath);
            var stopwatch = Stopwatch.StartNew();

            // Look for an existing manifest entry for this GKG file.
            var manifest = await _db.IngestionFiles
                .SingleOrDefaultAsync(
                    file => file.FileName == fileName &&
                            file.DatasetType == "GKG",
                    cancellationToken);

            // Skip files that have already completed successfully.
            if (manifest?.Status == "Completed")
            {
                return new GkgIngestionResult
                {
                    Manifest = manifest,
                    WasSkipped = true
                };
            }

            // Create a manifest entry for a file being processed for the first time.
            if (manifest == null)
            {
                manifest = new IngestionFile
                {
                    FileName = fileName,
                    DatasetType = "GKG",
                    SourcePath = filePath,
                    Status = "Pending"
                };

                _db.IngestionFiles.Add(manifest);
            }

            // Initialise the manifest for this ingestion attempt.
            manifest.SourcePath = filePath;
            manifest.Status = "Processing";
            manifest.ErrorMessage = null;
            manifest.StartedAtUtc = DateTime.UtcNow;
            manifest.CompletedAtUtc = null;
            manifest.RecordsScanned = 0;
            manifest.RecordsImported = 0;
            manifest.RecordsSkipped = 0;

            var articles = new List<GkgArticleData>();

            try
            {
                // Persist the Processing status before reading the file.
                await _db.SaveChangesAsync(cancellationToken);

                // Stream the source file instead of loading it entirely into memory.
                using var reader = new StreamReader(filePath);

                string? line;

                while ((line = await reader.ReadLineAsync(cancellationToken)) != null)
                {
                    manifest.RecordsScanned++;

                    // Count blank lines as skipped records.
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        manifest.RecordsSkipped++;
                        continue;
                    }

                    // Split the source line into its tab-separated fields.
                    var fields = line.Split('\t');

                    // Validate the field count, record identifier and timestamp.
                    if (fields.Length != ExpectedFieldCount ||
                        string.IsNullOrWhiteSpace(fields[0]) ||
                        !DateTime.TryParseExact(
                            fields[1],
                            "yyyyMMddHHmmss",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.AssumeUniversal |
                            DateTimeStyles.AdjustToUniversal,
                            out var timestamp))
                    {
                        manifest.RecordsSkipped++;
                        continue;
                    }

                    // Only process records belonging to selected news publishers.
                    // GDELT stores the publisher identifier in field 3.
                    if (!NewsSourceFilter.IsAllowedSource(fields[3]))
                    {
                        manifest.RecordsSkipped++;
                        continue;
                    }

                    // Convert the accepted GKG record into a processing DTO.
                    var article = MapRecord(fields, timestamp);

                    articles.Add(article);
                    manifest.RecordsImported++;
                }

                // Record successful parsing, but do not mark the file Completed.
                // The matching pipeline owns final completion after Article persistence.
                stopwatch.Stop();
                manifest.ProcessingDurationSeconds = stopwatch.Elapsed.TotalSeconds;

                await _db.SaveChangesAsync(cancellationToken);

                return new GkgIngestionResult
                {
                    Manifest = manifest,
                    Articles = articles,
                    WasSkipped = false
                };
            }
            catch (Exception ex)
            {
                // Record the exception and mark this attempt as failed.
                manifest.Status = "Failed";
                manifest.ErrorMessage = ex.Message.Length > 4000
                    ? ex.Message[..4000]
                    : ex.Message;
                manifest.CompletedAtUtc = DateTime.UtcNow;

                stopwatch.Stop();
                manifest.ProcessingDurationSeconds = stopwatch.Elapsed.TotalSeconds;

                // No final Articles have been persisted by this ingestion stage.
                manifest.RecordsImported = 0;

                // Attempt to save failure information even if cancellation occurred.
                await _db.SaveChangesAsync(CancellationToken.None);

                throw;
            }
        }

        /// <summary>
        /// Maps the selected GKG source fields onto a processing DTO.
        /// </summary>
        private static GkgArticleData MapRecord(
            string[] fields,
            DateTime timestamp)
        {
            return new GkgArticleData
            {
                // GKG record timestamp.
                RecordTimestampUtc = timestamp,

                // Source and article identification.
                SourceCollectionIdentifier = EmptyToNull(fields[2]),
                SourceCommonName = EmptyToNull(fields[3]),
                DocumentIdentifier = EmptyToNull(fields[4]),

                // Counts and extracted themes.
                Counts = EmptyToNull(fields[5]),
                V2Themes = EmptyToNull(fields[7]),

                // Geographic references.
                Locations = EmptyToNull(fields[9]),

                // People and organisations identified in the document.
                V2Persons = EmptyToNull(fields[12]),
                V2Organizations = EmptyToNull(fields[14]),

                // Tone, dates and Global Content Analysis Measures.
                V2Tone = EmptyToNull(fields[15]),
                Dates = EmptyToNull(fields[16]),
                Gcam = EmptyToNull(fields[17]),

                // Images and embedded media.
                SharingImage = EmptyToNull(fields[18]),
                RelatedImages = EmptyToNull(fields[19]),
                SocialImageEmbeds = EmptyToNull(fields[20]),
                SocialVideoEmbeds = EmptyToNull(fields[21]),

                // Extracted quotations, names and numerical amounts.
                Quotations = EmptyToNull(fields[22]),
                AllNames = EmptyToNull(fields[23]),
                Amounts = EmptyToNull(fields[24]),

                // Additional article metadata.
                Extras = EmptyToNull(fields[26])
            };
        }

        /// <summary>
        /// Converts empty or whitespace-only source values to null.
        /// </summary>
        private static string? EmptyToNull(string value) =>
            string.IsNullOrWhiteSpace(value) ? null : value;
    }
}
