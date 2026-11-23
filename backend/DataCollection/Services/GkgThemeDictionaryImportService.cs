using Data;
using Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace DataCollection.Services;

public class GkgThemeDictionaryImportService
{
    private readonly IIngestionDbContext _dbContext;

    public GkgThemeDictionaryImportService(IIngestionDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task ImportAsync()
    {
        Console.WriteLine();
        Console.WriteLine("GKG theme dictionary import started.");
        Console.WriteLine();

        var repositoryRoot = FindRepositoryRoot();

        var dictionaryPath = Path.Combine(
            repositoryRoot,
            "data",
            "reference",
            "gkg-theme-dictionary.json");

        if (!File.Exists(dictionaryPath))
        {
            throw new FileNotFoundException(
                "GKG theme dictionary was not found.",
                dictionaryPath);
        }

        Console.WriteLine($"Dictionary: {dictionaryPath}");
        Console.WriteLine();

        var json = await File.ReadAllTextAsync(dictionaryPath);

        var dictionaryEntries = JsonSerializer.Deserialize<List<GkgThemeDictionaryEntry>>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (dictionaryEntries == null || dictionaryEntries.Count == 0)
        {
            Console.WriteLine("The dictionary is empty. Nothing to import.");
            return;
        }

        Console.WriteLine($"Dictionary entries loaded: {dictionaryEntries.Count:N0}");

        var existingCodes = await _dbContext.GkgThemes
            .Select(theme => theme.Code)
            .ToHashSetAsync();

        var newThemes = dictionaryEntries
            .Where(theme => !existingCodes.Contains(theme.Code))
            .Select(theme => new GkgTheme
            {
                Code = theme.Code,
                Label = theme.Label
            })
            .ToList();

        Console.WriteLine($"Existing themes: {existingCodes.Count:N0}");
        Console.WriteLine($"New themes to import: {newThemes.Count:N0}");
        Console.WriteLine($"Already present: {dictionaryEntries.Count - newThemes.Count:N0}");
        Console.WriteLine();

        if (newThemes.Count == 0)
        {
            Console.WriteLine("All dictionary themes already exist in the database.");
            return;
        }

        _dbContext.GkgThemes.AddRange(newThemes);

        await _dbContext.SaveChangesAsync();

        Console.WriteLine($"Successfully imported {newThemes.Count:N0} themes.");
        Console.WriteLine("GKG theme dictionary import completed.");
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory != null)
        {
            var referenceDirectory = Path.Combine(
                directory.FullName,
                "data",
                "reference");

            var scriptsDirectory = Path.Combine(
                directory.FullName,
                "scripts");

            if (Directory.Exists(referenceDirectory) &&
                Directory.Exists(scriptsDirectory))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException(
            "Could not locate the repository root containing data/reference and scripts directories.");
    }

    private class GkgThemeDictionaryEntry
    {
        public string Code { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public int OccurrenceCount { get; set; }
    }
}
