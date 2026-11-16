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
            options.UseSqlServer(connectionString));

        services.AddScoped<GkgIngestionService>();

        var serviceProvider = services.BuildServiceProvider();

        Console.WriteLine("DataCollection application started.");
        Console.WriteLine("MatchingTestDb connection configured.");

        // The ingestion service can now be resolved through dependency injection.
    }
}
