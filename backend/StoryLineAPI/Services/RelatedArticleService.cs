using Data;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace StoryLineAPI.Services
{
    public class RelatedArticleService
    {
        private const double ThemeWeight = 1.0;
        private const double MaxThemeScore = 12.0;
        private const double PersonWeight = 8.0;
        private const double OrganisationWeight = 6.0;
        private const double CityWeight = 3.0;
        private const double CountryWeight = 1.0;

        private readonly StoryLineDbContext _db;

        public RelatedArticleService(StoryLineDbContext db)
        {
            _db = db;
        }

        public async Task<List<object>> GetRelatedArticlesAsync(
            Guid articleId,
            int? limit)
        {
            int resultLimit = Math.Clamp(limit ?? 6, 1, 12);

            var sourceArticle = await _db.Articles
                .AsNoTracking()
                .FirstOrDefaultAsync(article => article.Id == articleId);

            if (sourceArticle == null)
                return [];

            var sourceThemes = ParseThemes(sourceArticle.V2Themes);
            var sourcePeople = ParseValues(sourceArticle.V2Persons);
            var sourceOrganisations = ParseValues(sourceArticle.V2Organizations);
            var sourceLocations = ParseLocations(sourceArticle.Locations);

            var candidates = await _db.Articles
                .AsNoTracking()
                .Where(article =>
                    article.Id != articleId &&
                    article.Title != null &&
                    article.DocumentIdentifier != null &&
                    !article.DocumentIdentifier.Contains("/sounds/play/"))
                .ToListAsync();

            var results = candidates
                .Select(candidate =>
                {
                    var candidateThemes = ParseThemes(candidate.V2Themes);
                    var candidatePeople = ParseValues(candidate.V2Persons);
                    var candidateOrganisations = ParseValues(candidate.V2Organizations);
                    var candidateLocations = ParseLocations(candidate.Locations);

                    var sharedThemes = sourceThemes
                        .Intersect(candidateThemes)
                        .ToList();

                    var sharedPeople = sourcePeople
                        .Intersect(candidatePeople)
                        .ToList();

                    var sharedOrganisations = sourceOrganisations
                        .Intersect(candidateOrganisations)
                        .ToList();

                    var sharedCities = sourceLocations.Cities
                        .Intersect(candidateLocations.Cities)
                        .ToList();

                    var sharedCountries = sourceLocations.Countries
                        .Intersect(candidateLocations.Countries)
                        .ToList();

                    double themeScore = sharedThemes.Count * ThemeWeight;

                    themeScore = Math.Min(themeScore, MaxThemeScore);

                    double peopleScore = sharedPeople.Count * PersonWeight;
                    double organisationScore =
                        sharedOrganisations.Count * OrganisationWeight;

                    double cityScore = sharedCities.Count * CityWeight;

                    // Do not award country points for a country where
                    // a shared city has already matched.
                    var countriesWithSharedCities = sharedCities
                        .Select(city => city.CountryCode)
                        .ToHashSet(StringComparer.OrdinalIgnoreCase);

                    var countriesToScore = sharedCountries
                        .Where(country =>
                            !countriesWithSharedCities.Contains(country))
                        .ToList();

                    double countryScore =
                        countriesToScore.Count * CountryWeight;

                    double totalScore =
                        themeScore +
                        peopleScore +
                        organisationScore +
                        cityScore +
                        countryScore;

                    // Return original city names rather than normalised names.
                    var sharedLocationNames = sharedCities
                        .Select(city => city.DisplayName)
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList();

                    return new
                    {
                        Article = candidate,
                        Score = totalScore,
                        SharedThemes = sharedThemes,
                        SharedPeople = sharedPeople,
                        SharedOrganisations = sharedOrganisations,
                        SharedLocations = sharedLocationNames,
                        SharedCityNames = sharedLocationNames,
                        SharedCountryCodes = sharedCountries
                    };
                })
                .Where(result => result.Score > 0)
                .OrderByDescending(result => result.Score)
                .ThenByDescending(result => result.Article.RecordTimestampUtc)
                .ThenByDescending(result => result.Article.Id)
                .Take(resultLimit)
                .Select(result => (object)new
                {
                    result.Article.Id,
                    Headline = result.Article.Title,
                    Description = result.Article.Content,
                    Image = !string.IsNullOrWhiteSpace(result.Article.ImageUrl)
                        ? result.Article.ImageUrl
                        : result.Article.SharingImage,
                    Publisher = result.Article.SourceCommonName,
                    PublishedAtUtc = result.Article.RecordTimestampUtc,
                    ArticleUrl = result.Article.Link,
                    Themes = ParseThemes(result.Article.V2Themes),
                    result.Score,
                    result.SharedThemes,
                    result.SharedPeople,
                    result.SharedOrganisations,
                    result.SharedLocations,
                    result.SharedCityNames,
                    result.SharedCountryCodes
                })
                .ToList();

            return results;
        }

        // Parse GDELT themes and remove irrelevant taxonomy entries.
        private static HashSet<string> ParseThemes(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return [];

            return raw
                .Split(';', StringSplitOptions.RemoveEmptyEntries)
                .Select(theme => theme.Split(',')[0].Trim())
                .Where(theme =>
                    !string.IsNullOrWhiteSpace(theme) &&
                    !theme.StartsWith(
                        "TAX_ETHNICITY_",
                        StringComparison.OrdinalIgnoreCase) &&
                    !theme.StartsWith(
                        "TAX_WORLDLANGUAGES_",
                        StringComparison.OrdinalIgnoreCase))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
        }

        // Parse GDELT people and organisations into unique names.
        private static HashSet<string> ParseValues(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return [];

            return raw
                .Split(';', StringSplitOptions.RemoveEmptyEntries)
                .Select(entry => entry.Trim())
                .Where(entry => !string.IsNullOrWhiteSpace(entry))
                .Select(entry =>
                {
                    // GDELT entity counts are appended after the final comma.
                    var separatorIndex = entry.LastIndexOf(',');

                    return separatorIndex == -1
                        ? entry
                        : entry[..separatorIndex].Trim();
                })
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Select(NormaliseText)
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
        }

        // Parse city and country locations from the GDELT location format.
        private static ParsedLocations ParseLocations(string? raw)
        {
            var cities = new HashSet<CityLocation>();
            var countries = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            if (string.IsNullOrWhiteSpace(raw))
                return new ParsedLocations(cities, countries);

            foreach (var entry in raw.Split(
                         ';',
                         StringSplitOptions.RemoveEmptyEntries))
            {
                var fields = entry.Split('#');

                if (fields.Length < 7)
                    continue;

                var type = fields[0].Trim();
                var name = fields[1].Trim();
                var countryCode = fields[2].Trim();

                if (string.IsNullOrWhiteSpace(name) ||
                    string.IsNullOrWhiteSpace(countryCode))
                {
                    continue;
                }

                if (type == "1")
                {
                    countries.Add(countryCode);
                }
                else if (type == "4")
                {
                    var normalisedCity = NormaliseCity(name);

                    if (!string.IsNullOrWhiteSpace(normalisedCity))
                    {
                        cities.Add(new CityLocation(
                            countryCode,
                            normalisedCity,
                            name));
                    }

                    countries.Add(countryCode);
                }
            }

            return new ParsedLocations(cities, countries);
        }

        // Normalise text while preserving word boundaries.
        private static string NormaliseText(string value)
        {
            return string.Join(
                " ",
                value.Trim()
                    .ToLowerInvariant()
                    .Split(
                        ' ',
                        StringSplitOptions.RemoveEmptyEntries));
        }

        // Normalise city names for comparison.
        private static string NormaliseCity(string value)
        {
            return Regex.Replace(
                value.ToLowerInvariant(),
                @"[^a-z0-9]",
                "");
        }

        private sealed record CityLocation(
            string CountryCode,
            string Name,
            string DisplayName);

        private sealed record ParsedLocations(
            HashSet<CityLocation> Cities,
            HashSet<string> Countries);
    }
}