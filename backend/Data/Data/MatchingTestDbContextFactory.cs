using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Data.Data;

public class MatchingTestDbContextFactory : IDesignTimeDbContextFactory<MatchingTestDbContext>
{
    public MatchingTestDbContext CreateDbContext(string[] args)
    {
        string appSettingsPath = FindAppSettings();

        var configuration = new ConfigurationBuilder()
            .SetBasePath(Path.GetDirectoryName(appSettingsPath)!)
            .AddJsonFile(Path.GetFileName(appSettingsPath), optional: false)
            .Build();

        var connectionString = configuration.GetConnectionString("MatchingTestDb")
            ?? throw new InvalidOperationException(
                "MatchingTestDb connection string was not found.");

        var optionsBuilder = new DbContextOptionsBuilder<MatchingTestDbContext>();

        optionsBuilder.UseSqlServer(connectionString, sql =>
            sql.CommandTimeout(180));

        return new MatchingTestDbContext(optionsBuilder.Options);
    }

    private static string FindAppSettings()
    {
        var directory = new DirectoryInfo(Directory.GetCurrentDirectory());

        while (directory != null)
        {
            var directPath = Path.Combine(directory.FullName, "appsettings.json");

            if (File.Exists(directPath))
            {
                return directPath;
            }

            var projectPath = Path.Combine(
                directory.FullName,
                "DataCollection",
                "appsettings.json");

            if (File.Exists(projectPath))
            {
                return projectPath;
            }

            directory = directory.Parent;
        }

        throw new FileNotFoundException(
            "Could not locate DataCollection/appsettings.json.");
    }
}
