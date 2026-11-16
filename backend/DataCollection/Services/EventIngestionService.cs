using System.Diagnostics;
using Data;
using Data.Models;
using Microsoft.EntityFrameworkCore;

namespace DataCollection.Services
{
    /// <summary>
    /// Imports GDELT Events dataset files into the database.
    /// Only imports events associated with matched articles through Mentions records.
    /// </summary>
    public class EventIngestionService
    {
        // GDELT Events records contain 61 tab-separated fields.
        private const int ExpectedFieldCount = 61;

        // Save records in batches to limit the amount of tracked data in memory.
        private const int BatchSize = 500;

        private readonly Project300DbContext _db;

        public EventIngestionService(Project300DbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Imports a single Events dataset file and records its processing results.
        /// Only imports events referenced by the selected Mentions records.
        /// </summary>
        public async Task<IngestionFile> ImportFileAsync(
            string filePath,
            CancellationToken cancellationToken = default)
        {
            // Resolve the source path and confirm the file exists.
            filePath = Path.GetFullPath(filePath);

            if (!File.Exists(filePath))
                throw new FileNotFoundException(
                    "Events source file not found.", filePath);

            var fileName = Path.GetFileName(filePath);
            var stopwatch = Stopwatch.StartNew();

            // Find an existing manifest entry for this dataset file.
            var manifest = await _db.IngestionFiles
                .SingleOrDefaultAsync(
                    file => file.FileName == fileName &&
                            file.DatasetType == "Events",
                    cancellationToken);

            // Avoid importing a file that has already completed successfully.
            if (manifest?.Status == "Completed")
                return manifest;

            // Create a manifest entry if this file has not been processed before.
            if (manifest == null)
            {
                manifest = new IngestionFile
                {
                    FileName = fileName,
                    DatasetType = "Events",
                    SourcePath = filePath,
                    Status = "Pending"
                };

                _db.IngestionFiles.Add(manifest);
            }

            // Reset the manifest for this processing attempt.
            manifest.SourcePath = filePath;
            manifest.Status = "Processing";
            manifest.ErrorMessage = null;
            manifest.StartedAtUtc = DateTime.UtcNow;
            manifest.CompletedAtUtc = null;
            manifest.RecordsScanned = 0;
            manifest.RecordsImported = 0;
            manifest.RecordsSkipped = 0;

            // Persist the initial status before importing records.
            await _db.SaveChangesAsync(cancellationToken);

            var batch = new List<EventRecord>(BatchSize);

            try
            {
                // Retrieve the distinct event IDs associated with matched
                // articles through the Mentions records already imported.
                var selectedEventIdList = await _db.MentionRecords
                    .AsNoTracking()
                    .Where(record =>
                        record.GlobalEventId != null &&
                        record.GlobalEventId != "")
                    .Select(record => record.GlobalEventId)
                    .Distinct()
                    .ToListAsync(cancellationToken);

                // Use a HashSet to make event ID lookups efficient while
                // processing the potentially large Events source file.
                var selectedEventIds = selectedEventIdList
                    .Where(eventId => !string.IsNullOrWhiteSpace(eventId))
                    .Select(eventId => eventId.Trim())
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                // Keep each file's record inserts within one database transaction.
                await using var transaction =
                    await _db.Database.BeginTransactionAsync(cancellationToken);

                using var reader = new StreamReader(filePath);

                string? line;

                // Read the file one line at a time rather than loading it entirely into memory.
                while ((line = await reader.ReadLineAsync(cancellationToken)) != null)
                {
                    manifest.RecordsScanned++;

                    // Count blank lines as skipped records.
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        manifest.RecordsSkipped++;
                        continue;
                    }

                    // Split the tab-separated source record into its fields.
                    var fields = line.Split('\t');

                    // Skip malformed records and records without an event ID.
                    if (fields.Length != ExpectedFieldCount ||
                        string.IsNullOrWhiteSpace(fields[0]))
                    {
                        manifest.RecordsSkipped++;
                        continue;
                    }

                    // GDELT Events stores GlobalEventID in field 0.
                    var globalEventId = fields[0].Trim();

                    // Only import events referenced by the selected Mentions records.
                    if (!selectedEventIds.Contains(globalEventId))
                    {
                        manifest.RecordsSkipped++;
                        continue;
                    }

                    // Map the selected source record to the EventRecord entity.
                    batch.Add(MapRecord(fields));

                    // Persist each full batch before continuing through the file.
                    if (batch.Count >= BatchSize)
                        await SaveBatchAsync(batch, manifest, cancellationToken);
                }

                // Save any remaining records that did not fill a complete batch.
                if (batch.Count > 0)
                    await SaveBatchAsync(batch, manifest, cancellationToken);

                // Record successful completion and the total processing duration.
                manifest.Status = "Completed";
                manifest.CompletedAtUtc = DateTime.UtcNow;

                stopwatch.Stop();
                manifest.ProcessingDurationSeconds =
                    stopwatch.Elapsed.TotalSeconds;

                await _db.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return manifest;
            }
            catch (Exception ex)
            {
                // Record the failure details and processing duration.
                manifest.Status = "Failed";
                manifest.ErrorMessage = ex.Message.Length > 4000
                    ? ex.Message[..4000]
                    : ex.Message;
                manifest.CompletedAtUtc = DateTime.UtcNow;

                stopwatch.Stop();
                manifest.ProcessingDurationSeconds =
                    stopwatch.Elapsed.TotalSeconds;

                // The transaction rolls back all record inserts when an import fails.
                manifest.RecordsImported = 0;

                // Detach any event records still tracked by EF Core before
                // attempting to save the manifest's failure information.
                foreach (var entry in _db.ChangeTracker
                             .Entries<EventRecord>().ToList())
                {
                    entry.State = EntityState.Detached;
                }

                // Attempt to record the failure even if cancellation occurred.
                await _db.SaveChangesAsync(CancellationToken.None);
                throw;
            }
        }

        /// <summary>
        /// Inserts a batch of event records and updates the imported-record count.
        /// </summary>
        private async Task SaveBatchAsync(
            List<EventRecord> batch,
            IngestionFile manifest,
            CancellationToken cancellationToken)
        {
            // Add and persist the current batch.
            _db.EventRecords.AddRange(batch);
            await _db.SaveChangesAsync(cancellationToken);

            // Update the manifest after the batch has been saved successfully.
            manifest.RecordsImported += batch.Count;

            // Detach inserted records to keep EF Core's change tracker small.
            foreach (var record in batch)
                _db.Entry(record).State = EntityState.Detached;

            batch.Clear();
        }

        /// <summary>
        /// Maps the 61 tab-separated GDELT Events fields to an EventRecord.
        /// </summary>
        private static EventRecord MapRecord(string[] f)
        {
            return new EventRecord
            {
                // Event identifier and date components.
                GlobalEventId = f[0],
                Day = EmptyToNull(f[1]),
                MonthYear = EmptyToNull(f[2]),
                Year = EmptyToNull(f[3]),

                // Actor 1 identification and classification.
                Actor1Code = EmptyToNull(f[5]),
                Actor1Name = EmptyToNull(f[6]),
                Actor1CountryCode = EmptyToNull(f[7]),
                Actor1KnownGroupCode = EmptyToNull(f[8]),
                Actor1EthnicCode = EmptyToNull(f[9]),
                Actor1Religion1Code = EmptyToNull(f[10]),
                Actor1Religion2Code = EmptyToNull(f[11]),
                Actor1Type1Code = EmptyToNull(f[12]),
                Actor1Type2Code = EmptyToNull(f[13]),
                Actor1Type3Code = EmptyToNull(f[14]),

                // Actor 2 identification and classification.
                Actor2Code = EmptyToNull(f[15]),
                Actor2Name = EmptyToNull(f[16]),
                Actor2CountryCode = EmptyToNull(f[17]),
                Actor2KnownGroupCode = EmptyToNull(f[18]),
                Actor2EthnicCode = EmptyToNull(f[19]),
                Actor2Religion1Code = EmptyToNull(f[20]),
                Actor2Religion2Code = EmptyToNull(f[21]),
                Actor2Type1Code = EmptyToNull(f[22]),
                Actor2Type2Code = EmptyToNull(f[23]),
                Actor2Type3Code = EmptyToNull(f[24]),

                // Event classification, significance and reporting statistics.
                IsRootEvent = EmptyToNull(f[25]),
                EventCode = EmptyToNull(f[26]),
                EventBaseCode = EmptyToNull(f[27]),
                EventRootCode = EmptyToNull(f[28]),
                QuadClass = EmptyToNull(f[29]),
                GoldsteinScale = EmptyToNull(f[30]),
                NumMentions = EmptyToNull(f[31]),
                NumSources = EmptyToNull(f[32]),
                NumArticles = EmptyToNull(f[33]),
                AvgTone = EmptyToNull(f[34]),

                // Geographic information associated with Actor 1.
                Actor1GeoType = EmptyToNull(f[35]),
                Actor1GeoFullName = EmptyToNull(f[36]),
                Actor1GeoCountryCode = EmptyToNull(f[37]),

                // Geographic information associated with Actor 2.
                Actor2GeoType = EmptyToNull(f[43]),
                Actor2GeoFullName = EmptyToNull(f[44]),
                Actor2GeoCountryCode = EmptyToNull(f[45]),

                // Geographic information associated with the action.
                ActionGeoType = EmptyToNull(f[51]),
                ActionGeoFullName = EmptyToNull(f[52]),
                ActionGeoCountryCode = EmptyToNull(f[53]),

                // Source publication timestamp and URL.
                DateAdded = EmptyToNull(f[59]),
                SourceUrl = EmptyToNull(f[60])
            };
        }

        /// <summary>
        /// Converts empty or whitespace-only source values to null.
        /// </summary>
        private static string? EmptyToNull(string value) =>
            string.IsNullOrWhiteSpace(value) ? null : value;
    }
}
