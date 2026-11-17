using Data;
using DataCollection.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DataCollection;

internal class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Matching Test GKG ingestion started.");
        Console.WriteLine();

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

        await using var serviceProvider = services.BuildServiceProvider();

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

        // Resolve the ingestion service and process each GKG file.
        await using var scope = serviceProvider.CreateAsyncScope();

        var ingestionService = scope.ServiceProvider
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
