using Google.Cloud.BigQuery.V2;
using StoryLineAPI.Models;
using Google;

namespace StoryLineAPI.Services
{
    // Turns a search request into a BigQuery query on GDELT and returns clean results
    // Built in steps: checks, SQL, running it 
    public class BigQuerySearchService
    {
        private readonly BigQueryClient _client;
        private readonly long _maxBytesBilled;
        private readonly int _maxDays;

        // GDELT data starts here, so earlier dates return nothing
        private static readonly DateOnly GdeltStartDate = new DateOnly(2015, 2, 19);

        // Longest text we accept in a text box, to stop silly inputs
        private const int MaxTextLength = 100;

        // BigQueryClient comes from Program.cs
        // Limits come from appsettings.json if set, otherwise these defaults are used
        public BigQuerySearchService(BigQueryClient client, IConfiguration config)
        {
            _client = client;

            var settings = config.GetSection("BigQuery");
            _maxBytesBilled = settings.GetValue<long>("MaxBytesBilled", 5_000_000_000);
            _maxDays = settings.GetValue<int>("MaxDays", 7);
        }

        // Checks the request before anything is sent to BigQuery
        // Returns an error message to show the user, or null if the request is fine
        public string? Validate(GdeltSearchRequest request)
        {
            // Dates
            if (request.FromDate == default || request.ToDate == default)
                return "Please choose a from date and a to date.";

            if (request.ToDate < request.FromDate)
                return "The to date can't be before the from date.";

            if (request.FromDate < GdeltStartDate)
                return "Searches can't go back before 19 February 2015.";

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            if (request.ToDate > today)
                return "The to date can't be in the future.";

            // +1 so the 10th to the 16th counts as 7 days, not 6
            var days = request.ToDate.DayNumber - request.FromDate.DayNumber + 1;
            if (days > _maxDays)
                return $"Searches can cover at most {_maxDays} days.";

            // Text boxes
            if (TooLong(request.Keywords) || TooLong(request.Person) || TooLong(request.Organisation))
                return $"Search text can be at most {MaxTextLength} characters.";

            // Topic must be one from the dropdown
            if (!string.IsNullOrWhiteSpace(request.Topic)
                 && !GdeltQueryBuilder.TopicThemes.ContainsKey(request.Topic))
                return $"Unknown topic: {request.Topic}.";

            // Every source must be one of ours
            foreach (var source in request.Sources)
            {
                if (!GdeltQueryBuilder.ApprovedSources.Contains(source, StringComparer.OrdinalIgnoreCase))
                    return $"Unknown source: {source}.";
            }

            return null;
        }

        // Runs a search from start to finish and returns clean results
        // Throws GdeltSearchException with a user friendly message if the search cant go ahead
        public async Task<GdeltSearchResult> SearchAsync(GdeltSearchRequest request)
        {
            // Check the request
            var error = Validate(request);
            if (error != null)
                throw new GdeltSearchException(error);

            // Build the SQL and parameters
            var (sql, parameters) = GdeltQueryBuilder.BuildSql(request);

            try
            {
                // Dry run: free, just asks how much the query would scan
                var dryRun = await _client.CreateQueryJobAsync(sql, parameters,
                    new QueryOptions { DryRun = true });

                var estimatedBytes = dryRun.Resource.Statistics.TotalBytesProcessed ?? 0;

                if (estimatedBytes > _maxBytesBilled)
                    throw new GdeltSearchException(
                        "This search is too large. Try fewer days or remove the topic filter.");

                // Run it for real. MaximumBytesBilled is a second safety net:
                // BigQuery itself refuses if the query would go over the limit
                var results = await _client.ExecuteQueryAsync(sql, parameters,
                    new QueryOptions { MaximumBytesBilled = _maxBytesBilled });

                // Turn each row into a clean GdeltArticle
                var articles = new List<GdeltArticle>();

                foreach (var row in results)
                {
                    var url = row["DocumentIdentifier"] as string ?? "";
                    var title = GdeltParser.CleanTitle(row["Title"] as string);

                    articles.Add(new GdeltArticle
                    {
                        // Some articles have no title in GDELT, so fall back to the URL
                        Title = title != "" ? title : url,
                        Url = url,
                        ImageUrl = row["SharingImage"] as string,
                        SourceName = row["SourceCommonName"] as string ?? "",
                        PublishedAt = GdeltParser.ParseGdeltDate((long)row["DATE"]),
                        People = GdeltParser.ParseNames(row["V2Persons"] as string),
                        Organisations = GdeltParser.ParseNames(row["V2Organizations"] as string),
                        Tone = GdeltParser.ParseTone(row["V2Tone"] as string)
                    });
                }

                // Send it all back
                return new GdeltSearchResult
                {
                    Results = articles,
                    Count = articles.Count,
                    BytesProcessed = estimatedBytes
                };
            }
            catch (GoogleApiException ex)
            {
                // Anything BigQuery itself rejected, including going over MaximumBytesBilled
                throw new GdeltSearchException(
                    "The search couldn't be run on BigQuery. Try a smaller search.", ex);
            }
        }

        private static bool TooLong(string? text) =>
            text != null && text.Length > MaxTextLength;
    }
}