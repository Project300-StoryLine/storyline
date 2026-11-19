using Data;
using Data.Data.Services;
using DataCollection.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.ML;

namespace DataCollection;

internal class Program
{
    static async Task Main(string[] args)
    {
        // Load configuration.
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        // Get connection string.
        var connectionString = configuration.GetConnectionString("MatchingTestDb")
            ?? throw new InvalidOperationException(
                "MatchingTestDb connection string was not found.");

        // Configure and create DbContext.
        var options = new DbContextOptionsBuilder<MatchingTestDbContext>()
            .UseSqlServer(connectionString, sql =>
                sql.CommandTimeout(380))
            .Options;

        await using var context = new MatchingTestDbContext(options);

        // Import articles.
        var result = await ArticleImportService.MatchAndSaveAsync(context);

        // Display import statistics.
        Console.WriteLine("Article Import Results");
        Console.WriteLine("----------------------");

        Console.WriteLine($"RSS articles: {result.TotalRssArticles}");

        Console.WriteLine($"Matched: {result.MatchedArticles}");

        Console.WriteLine($"Unmatched: {result.UnmatchedArticles}");

        Console.WriteLine($"Converted: {result.ConvertedArticles}");

        Console.WriteLine($"Inserted into database: {result.InsertedArticles}");

        Console.WriteLine($"Skipped duplicates: {result.SkippedDuplicates}");
        /*Console.WriteLine("Project 300 - Matching Test Data Ingestion");
        Console.WriteLine("-------------------------------------------");
        Console.WriteLine();
        Console.WriteLine("1. GKG ingestion");
        Console.WriteLine("2. RSS ingestion");
        Console.WriteLine("3. Both GKG and RSS ingestion");
        Console.WriteLine("4. Exit");
        Console.WriteLine();

        Console.Write("Select an option: ");
        string? selection = Console.ReadLine();

        if (selection == "4")
        {
            Console.WriteLine("Exiting application.");
            return;
        }

        if (selection != "1" && selection != "2" && selection != "3")
        {
            Console.WriteLine("Invalid selection.");
            return;
        }

        // Load configuration from appsettings.json.
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        // Configure dependency injection.
        var services = new ServiceCollection();

        var connectionString = configuration.GetConnectionString("MatchingTestDb")
            ?? throw new InvalidOperationException(
                "MatchingTestDb connection string was not found.");

        services.AddDbContext<MatchingTestDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
                sql.CommandTimeout(180)));

        services.AddScoped<GkgIngestionService>();
        services.AddScoped<RssIngestionService>();

        await using var serviceProvider = services.BuildServiceProvider();

        // Create a scope for the selected ingestion processes.
        await using var scope = serviceProvider.CreateAsyncScope();

        if (selection == "1" || selection == "3")
        {
            await RunGkgIngestionAsync(scope.ServiceProvider);
        }

        if (selection == "2" || selection == "3")
        {
            await RunRssIngestionAsync(scope.ServiceProvider);
        }

        Console.WriteLine();
        Console.WriteLine("Selected ingestion processes completed.");*/
    }

    /// <summary>
    /// Locates extracted GKG files and imports them into MatchingTestDb.
    /// </summary>
    private static async Task RunGkgIngestionAsync(
        IServiceProvider serviceProvider)
    {
        Console.WriteLine();
        Console.WriteLine("GKG ingestion started.");
        Console.WriteLine();

        // Locate the repository root and extracted GKG directory.
        var repositoryRoot = FindRepositoryRoot();
        var gkgDirectory = Path.Combine(
            repositoryRoot,
            "data",
            "extracted",
            "gkg");

        if (!Directory.Exists(gkgDirectory))
        {
            throw new DirectoryNotFoundException(
                $"Extracted GKG directory not found: {gkgDirectory}");
        }

        // Find all extracted GKG files.
        var gkgFiles = Directory.GetFiles(
            gkgDirectory,
            "*.gkg.csv",
            SearchOption.TopDirectoryOnly)
            .OrderBy(Path.GetFileName)
            .ToList();

        if (gkgFiles.Count == 0)
        {
            Console.WriteLine("No extracted GKG files were found.");
            Console.WriteLine($"Expected directory: {gkgDirectory}");
            return;
        }

        Console.WriteLine($"GKG directory: {gkgDirectory}");
        Console.WriteLine($"Files found: {gkgFiles.Count}");
        Console.WriteLine();

        // Resolve the GKG ingestion service and process each file.
        var ingestionService = serviceProvider
            .GetRequiredService<GkgIngestionService>();

        foreach (var filePath in gkgFiles)
        {
            Console.WriteLine($"Processing: {Path.GetFileName(filePath)}");

            var manifest = await ingestionService.ImportFileAsync(filePath);

            Console.WriteLine($"Status: {manifest.Status}");
            Console.WriteLine($"Scanned: {manifest.RecordsScanned}");
            Console.WriteLine($"Imported: {manifest.RecordsImported}");
            Console.WriteLine($"Skipped: {manifest.RecordsSkipped}");
            Console.WriteLine();
        }

        Console.WriteLine("GKG ingestion process completed.");
    }

    /// <summary>
    /// Downloads configured RSS feeds and imports their articles
    /// into MatchingTestDb.
    /// </summary>
    private static async Task RunRssIngestionAsync(
        IServiceProvider serviceProvider)
    {
        Console.WriteLine();
        Console.WriteLine("RSS ingestion started.");
        Console.WriteLine();

        var ingestionService = serviceProvider
            .GetRequiredService<RssIngestionService>();

        await ingestionService.ImportFeedsAsync();

        Console.WriteLine();
        Console.WriteLine("RSS ingestion process completed.");
    }

    /// <summary>
    /// Searches upwards from the application's output directory
    /// to locate the repository root.
    /// </summary>
    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory != null)
        {
            var scriptsDirectory = Path.Combine(directory.FullName, "scripts");
            var dataDirectory = Path.Combine(directory.FullName, "data");

            if (Directory.Exists(scriptsDirectory) &&
                Directory.Exists(dataDirectory))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException(
            "Could not locate the repository root containing scripts and data directories.");
    }
}
