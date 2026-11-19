using Google.Cloud.BigQuery.V2;
using StoryLineAPI.Models;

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

        // The BigQueryClient comes from Program.cs (AddSingleton),
        // the limits come from appsettings.json
        public BigQuerySearchService(BigQueryClient client, IConfiguration config)
        {
            _client = client;

            var settings = config.GetSection("BigQuery");
            _maxBytesBilled = settings.GetValue<long>("MaxBytesBilled");
            _maxDays = settings.GetValue<int>("MaxDays");   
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

        private static bool TooLong(string? text) =>
            text != null && text.Length > MaxTextLength;
    }
}

