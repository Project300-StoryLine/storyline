using Data;
using DataCollection.Services;
using DataCollection.Services.Matching;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DataCollection;

internal class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Project 300 - Article Matching Pipeline");
        Console.WriteLine("-------------------------------------------");
        Console.WriteLine();

        // Select the target database.
        Console.WriteLine("Select target database:");
        Console.WriteLine();
        Console.WriteLine("1. MatchingTestDb (Development/Test)");
        Console.WriteLine("2. StoryLine (Shared/Production)");
        Console.WriteLine("3. Exit");
        Console.WriteLine();

        Console.Write("Select database: ");
        string? databaseSelection = Console.ReadLine();

        if (databaseSelection == "3")
        {
            Console.WriteLine("Exiting application.");
            return;
        }

        if (databaseSelection != "1" && databaseSelection != "2")
        {
            Console.WriteLine("Invalid database selection.");
            return;
        }

        var selectedDatabase = databaseSelection == "1"
            ? "MatchingTestDb"
            : "StoryLine";

        Console.WriteLine();
        Console.WriteLine($"Selected database: {selectedDatabase}");
        Console.WriteLine();

        // Select the process to run.
        Console.WriteLine("Select process:");
        Console.WriteLine();
        Console.WriteLine("1. GKG parsing test");
        Console.WriteLine("2. RSS ingestion test");
        Console.WriteLine("3. Run complete article matching pipeline");
        Console.WriteLine("4. Import GKG theme dictionary");
        Console.WriteLine("5. Populate article theme associations");
        Console.WriteLine("6. Exit");
        Console.WriteLine();

        Console.Write("Select an option: ");
        string? selection = Console.ReadLine();

        if (selection == "6")
        {
            Console.WriteLine("Exiting application.");
            return;
        }

        if (selection != "1" && selection != "2" &&
            selection != "3" && selection != "4" &&
            selection != "5")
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

        var matchingTestConnectionString = configuration.GetConnectionString("MatchingTestDb")
            ?? throw new InvalidOperationException(
                "MatchingTestDb connection string was not found.");

        var storyLineConnectionString = configuration.GetConnectionString("StoryLine")
            ?? throw new InvalidOperationException(
                "StoryLine connection string was not found.");

        services.AddDbContext<MatchingTestDbContext>(options =>
            options.UseSqlServer(matchingTestConnectionString, sql =>
                sql.CommandTimeout(180)));

        services.AddDbContext<StoryLineDbContext>(options =>
            options.UseSqlServer(storyLineConnectionString, sql =>
                sql.CommandTimeout(180)));

        // Resolve the ingestion context based on the selected database.
        services.AddScoped<IIngestionDbContext>(serviceProvider =>
            databaseSelection == "1"
                ? serviceProvider.GetRequiredService<MatchingTestDbContext>()
                : serviceProvider.GetRequiredService<StoryLineDbContext>());

        services.AddScoped<GkgIngestionService>();
        services.AddScoped<RssIngestionService>();
        services.AddScoped<ArticleMatchingService>();
        services.AddScoped<ArticleIngestionService>();
        services.AddScoped<ArticleMatchingPipeline>();
        services.AddScoped<GkgThemeDictionaryImportService>();
        services.AddScoped<ArticleThemeAssociationService>();

        await using var serviceProvider = services.BuildServiceProvider();

        // Create a scope for the selected process.
        await using var scope = serviceProvider.CreateAsyncScope();

        // Verify the selected database connection.
        var selectedDbContext = scope.ServiceProvider
            .GetRequiredService<IIngestionDbContext>();

        var connection = selectedDbContext.Database.GetDbConnection();

        await connection.OpenAsync();

        Console.WriteLine();
        Console.WriteLine("Database connection verified.");
        Console.WriteLine($"Server: {connection.DataSource}");
        Console.WriteLine($"Database: {connection.Database}");
        Console.WriteLine();

        await connection.CloseAsync();

        switch (selection)
        {
            case "1":
                await RunGkgIngestionAsync(scope.ServiceProvider);
                break;

            case "2":
                await RunRssIngestionAsync(scope.ServiceProvider);
                break;

            case "3":
                await RunArticleMatchingPipelineAsync(scope.ServiceProvider);
                break;

            case "4":
                await RunGkgThemeDictionaryImportAsync(scope.ServiceProvider);
                break;

            case "5":
                await RunArticleThemeAssociationAsync(scope.ServiceProvider);
                break;
        }

        Console.WriteLine();
        Console.WriteLine($"Selected process completed using {selectedDatabase}.");
    }

    /// <summary>
    /// Locates extracted GKG files and tests their parsing.
    /// Successfully parsed files are returned to Pending status
    /// because this option does not persist final Articles.
    /// </summary>
    private static async Task RunGkgIngestionAsync(
        IServiceProvider serviceProvider)
    {
        Console.WriteLine();
        Console.WriteLine("GKG parsing test started.");
        Console.WriteLine();

        var gkgFiles = GetGkgFiles();

        if (gkgFiles.Count == 0)
        {
            Console.WriteLine("No extracted GKG files were found.");
            return;
        }

        var ingestionService = serviceProvider
            .GetRequiredService<GkgIngestionService>();

        var dbContext = serviceProvider
            .GetRequiredService<IIngestionDbContext>();

        foreach (var filePath in gkgFiles)
        {
            Console.WriteLine($"Processing: {Path.GetFileName(filePath)}");

            var result = await ingestionService.ImportFileAsync(filePath);

            if (result.WasSkipped)
            {
                Console.WriteLine("File skipped: already successfully processed.");
                Console.WriteLine();
                continue;
            }

            Console.WriteLine($"Scanned: {result.Manifest.RecordsScanned}");
            Console.WriteLine($"Accepted: {result.Articles.Count}");
            Console.WriteLine($"Skipped: {result.Manifest.RecordsSkipped}");

            // This is a parsing test only. No Articles are persisted,
            // so return the manifest to Pending for pipeline processing.
            result.Manifest.Status = "Pending";
            result.Manifest.RecordsImported = 0;
            result.Manifest.StartedAtUtc = null;
            result.Manifest.ProcessingDurationSeconds = null;

            await dbContext.SaveChangesAsync();

            Console.WriteLine("Manifest reset to Pending.");
            Console.WriteLine();
        }

        Console.WriteLine("GKG parsing test completed.");
    }

    /// <summary>
    /// Downloads configured RSS feeds and returns their articles as DTOs.
    /// </summary>
    private static async Task RunRssIngestionAsync(
        IServiceProvider serviceProvider)
    {
        Console.WriteLine();
        Console.WriteLine("RSS ingestion test started.");
        Console.WriteLine();

        var ingestionService = serviceProvider
            .GetRequiredService<RssIngestionService>();

        var articles = await ingestionService.ImportFeedsAsync();

        Console.WriteLine();
        Console.WriteLine($"Total RSS DTOs returned: {articles.Count}");
        Console.WriteLine("RSS ingestion test completed.");
    }

    /// <summary>
    /// Runs the complete RSS/GKG matching and Article persistence pipeline.
    /// </summary>
    private static async Task RunArticleMatchingPipelineAsync(
        IServiceProvider serviceProvider)
    {
        Console.WriteLine();
        Console.WriteLine("Starting complete article matching pipeline.");

        var gkgFiles = GetGkgFiles();

        if (gkgFiles.Count == 0)
        {
            Console.WriteLine("No extracted GKG files were found");
            return;
        }

        Console.WriteLine($"GKG files discovered: {gkgFiles.Count}");

        var pipeline = serviceProvider
            .GetRequiredService<ArticleMatchingPipeline>();

        await pipeline.RunAsync(gkgFiles);
    }

    /// <summary>
    /// Imports the GKG theme reference dictionary into the selected database.
    /// </summary>
    private static async Task RunGkgThemeDictionaryImportAsync(
        IServiceProvider serviceProvider)
    {
        Console.WriteLine();
        Console.WriteLine("Starting GKG theme dictionary import.");

        var importService = serviceProvider
            .GetRequiredService<GkgThemeDictionaryImportService>();

        await importService.ImportAsync();
    }

    /// <summary>
    /// Populates ArticleThemes associations from existing Article.V2Themes data.
    /// </summary>
    private static async Task RunArticleThemeAssociationAsync(
        IServiceProvider serviceProvider)
    {
        Console.WriteLine();
        Console.WriteLine("Starting article theme association process.");

        var associationService = serviceProvider
            .GetRequiredService<ArticleThemeAssociationService>();

        var result = await associationService.PopulateAssociationsAsync();

        Console.WriteLine();
        Console.WriteLine("Association processing summary:");
        Console.WriteLine($"Articles processed: {result.ArticlesProcessed}");
        Console.WriteLine($"Associations created: {result.AssociationsCreated}");
        Console.WriteLine($"Unknown theme codes: {result.UnknownThemeCodes}");
    }

    /// <summary>
    /// Locates all extracted GKG files.
    /// </summary>
    private static List<string> GetGkgFiles()
    {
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

        var gkgFiles = Directory.GetFiles(
            gkgDirectory,
            "*.gkg.csv",
            SearchOption.TopDirectoryOnly)
            .OrderBy(Path.GetFileName)
            .ToList();

        Console.WriteLine($"GKG directory: {gkgDirectory}");
        Console.WriteLine($"Files found: {gkgFiles.Count}");
        Console.WriteLine();

        return gkgFiles;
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