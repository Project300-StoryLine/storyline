using Google.Cloud.BigQuery.V2;
using StoryLineAPI.Models;

namespace StoryLineAPI.Services
{
    // Builds the BigQuery SQL for a GDELT search
    // Only builds text and parameters, it never talks to BigQuery itself
    public static class GdeltQueryBuilder
    {
        // Most results returned by one search
        public const int MaxResults = 100;

        // Sources users can search. Matches NewsSourceFilter in DataCollection
        public static readonly string[] ApprovedSources =
        {
            "rte.ie", "irishtimes.com", "irishexaminer.com", "thejournal.ie",
            "the42.ie", "breakingnews.ie", "irishcentral.com",
            "bbc.co.uk", "bbc.com", "theguardian.com"
        };

        // Topics shown in the dropdown, and the GDELT theme text each one matches
        // A theme matches if it contains any of these, eg. "HOUSING" matches ECON_HOUSING_PRICES
        public static readonly Dictionary<string, string[]> TopicThemes =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ["Housing"] = new[] { "HOUSING" },
                ["Health"] = new[] { "GENERAL_HEALTH", "MEDICAL" },
                ["Crime"] = new[] { "SOC_GENERALCRIME", "ARREST", "WB_1014_CRIMINAL_JUSTICE" },
                ["Politics"] = new[] { "USPEC_POLITICS_GENERAL1", "ELECTION" },
                ["Economy"] = new[] { "ECON_" },
                ["Education"] = new[] { "EDUCATION" },
                ["Climate"] = new[] { "CLIMATE_CHANGE", "ENV_" },
                ["Immigration"] = new[] { "IMMIGRATION" }
            };

        // Builds the SQL for a request, plus the parameter values to send with it
        // Only adds a condition for each filter the user actually filled in
        // Assumes the request has already passed Validate
        public static (string Sql, List<BigQueryParameter> Parameters) BuildSql(GdeltSearchRequest request)
        {
            var conditions = new List<string>();
            var parameters = new List<BigQueryParameter>();

            // Dates: this is what controls the cost, so its always included
            conditions.Add("_PARTITIONTIME BETWEEN TIMESTAMP(@fromDate) AND TIMESTAMP(@toDate)");
            parameters.Add(new BigQueryParameter("fromDate", BigQueryDbType.Date,
                request.FromDate.ToDateTime(TimeOnly.MinValue)));
            parameters.Add(new BigQueryParameter("toDate", BigQueryDbType.Date,
                request.ToDate.ToDateTime(TimeOnly.MinValue)));

            // Sources: use the ones picked, or all of ours if none were picked
            var sources = request.Sources.Count > 0
                ? request.Sources.Select(s => s.ToLowerInvariant()).ToArray()
                : ApprovedSources;
            conditions.Add("SourceCommonName IN UNNEST(@sources)");
            parameters.Add(new BigQueryParameter("sources", BigQueryDbType.Array, sources)
            {
                ArrayElementType = BigQueryDbType.String
            });

            // Skip BBC Sounds podcast pages, they arent articles
            conditions.Add("DocumentIdentifier NOT LIKE '%/sounds/%'");

            // Person: GDELT stores names without accents, so normalise first
            if (!string.IsNullOrWhiteSpace(request.Person))
            {
                conditions.Add("LOWER(V2Persons) LIKE @person");
                parameters.Add(new BigQueryParameter("person", BigQueryDbType.String,
                    $"%{GdeltParser.NormaliseForSearch(request.Person)}%"));
            }

            // Organisation
            if (!string.IsNullOrWhiteSpace(request.Organisation))
            {
                conditions.Add("LOWER(V2Organizations) LIKE @organisation");
                parameters.Add(new BigQueryParameter("organisation", BigQueryDbType.String,
                    $"%{GdeltParser.NormaliseForSearch(request.Organisation)}%"));
            }

            // Keywords: GDELT has no article text, so search the title OR the URL
            // URLs often contain the headline words, eg. "1599610-sinn-fein-gender"
            if (!string.IsNullOrWhiteSpace(request.Keywords))
            {
                conditions.Add(
                    "(LOWER(REGEXP_EXTRACT(Extras, r'<PAGE_TITLE>(.*?)</PAGE_TITLE>')) LIKE @keywords " +
                    "OR LOWER(DocumentIdentifier) LIKE @keywordsSlug)");
                parameters.Add(new BigQueryParameter("keywords", BigQueryDbType.String,
                    $"%{request.Keywords.Trim().ToLowerInvariant()}%"));
                parameters.Add(new BigQueryParameter("keywordsSlug", BigQueryDbType.String,
                    $"%{GdeltParser.NormaliseForSearch(request.Keywords).Replace(' ', '-')}%"));
            }

            // Topic: only now do we touch V2Themes, the expensive column
            if (!string.IsNullOrWhiteSpace(request.Topic))
            {
                var themeChecks = new List<string>();
                var codes = TopicThemes[request.Topic];

                for (int i = 0; i < codes.Length; i++)
                {
                    themeChecks.Add($"V2Themes LIKE @theme{i}");
                    parameters.Add(new BigQueryParameter($"theme{i}", BigQueryDbType.String,
                        $"%{codes[i]}%"));
                }

                // eg. (V2Themes LIKE @theme0 OR V2Themes LIKE @theme1)
                conditions.Add("(" + string.Join(" OR ", themeChecks) + ")");
            }

            // V2Themes is deliberately not in the SELECT, its only used for filtering
            var sql = $@"
                SELECT
                  DATE,
                  SourceCommonName,
                  DocumentIdentifier,
                  SharingImage,
                  REGEXP_EXTRACT(Extras, r'<PAGE_TITLE>(.*?)</PAGE_TITLE>') AS Title,
                  V2Persons,
                  V2Organizations,
                  V2Tone
                FROM `gdelt-bq.gdeltv2.gkg_partitioned`
                WHERE {string.Join("\n  AND ", conditions)}
                ORDER BY DATE DESC
                LIMIT {MaxResults}";

            return (sql, parameters);
        }
    }
}
