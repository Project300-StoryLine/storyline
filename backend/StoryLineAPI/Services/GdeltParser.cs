using System.Globalization;
using System.Net;
using System.Text;

namespace StoryLineAPI.Services
{
    // Turns raw GDELT values into clean values for the frontend
    // Each method matches an item on the cleanup list from the console tests
    public class GdeltParser
    {
        // Site names that get stuck on the end of titles
        private static readonly string[] TitleSuffixes =
        {
            " – The Irish Times",
            " - The Irish Times",
            " - BBC News",
            " - RTÉ"
        };

        // "Sinn F&#xE9;in set to publish... – The Irish Times"
        // becomes "Sinn Féin set to publish..."
        public static string CleanTitle(string? rawTitle)
        {
            if (string.IsNullOrWhiteSpace(rawTitle))
                return "";

            // Turn HTML codes like &#xE9 into real characters like é
            var title = WebUtility.HtmlDecode(rawTitle).Trim();

            // Guardian style: "Headline | Australia news", keep the part before the last |
            var pipeIndex = title.LastIndexOf(" | ");
            if (pipeIndex > 0)
                title = title.Substring(0, pipeIndex);

            // Remove known site names from the end
            foreach (var suffix in TitleSuffixes)
            {
                if (title.EndsWith(suffix))
                {
                    title = title.Substring(0, title.Length - suffix.Length);
                    break;
                }
            }

            return title.Trim();
        }

        // "David Brett,51;David Brett,332;Jamie Mcdonald,398"
        // becomes ["David Brett", "Jamie Mcdonald"]
        // Works for both V2Persons and V2Organizations
        public static List<string> ParseNames(string? raw)
        {
            var names = new List<string>();

            if (string.IsNullOrWhiteSpace(raw))
                return names;

            foreach (var entry in raw.Split(';'))
            {
                // Each entry is "Name,position", so keep the part before the last comma
                var commaIndex = entry.LastIndexOf(',');
                var name = commaIndex > 0 ? entry.Substring(0, commaIndex) : entry;
                name = name.Trim();

                // Skip blanks and names already added (ignoring case)
                if (name.Length > 0 && !names.Contains(name, StringComparer.OrdinalIgnoreCase))
                    names.Add(name);
            }

            return names;
        }

        // "-7.38,1.47,8.86,10.34,19.45,1.72,376"
        // becomes -7.38 (the first value is the overall tone)
        public static double ParseTone(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return 0;

            var first = raw.Split(',')[0];

            // InvariantCulture so "-7.38" is always read with a dot as the decimal point
            return double.TryParse(first, NumberStyles.Float, CultureInfo.InvariantCulture, out var tone)
                ? tone
                : 0;
        }

        // 20261117221500 becomes 2026-11-17 22:15:00 (UTC)
        public static DateTime ParseGdeltDate(long rawDate)
        {
            return DateTime.ParseExact(
                rawDate.ToString(),
                "yyyyMMddHHmmss",
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
        }

        // "Micheál Martin" becomes "micheal martin"
        // GDELT strips accents and apostrophes from names, so search input needs the same
        public static string NormaliseForSearch(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "";

            // Split letters from their accents (é becomes e + accent mark)
            var decomposed = input.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);

            var result = new StringBuilder();
            foreach (var c in decomposed)
            {
                // Drop the accent marks and apostrophes, keep everything else
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark
                    && c != '\'' && c != '’')
                {
                    result.Append(c);
                }
            }

            return result.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}
