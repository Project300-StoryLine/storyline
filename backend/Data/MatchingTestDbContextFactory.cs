using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Data;

public class MatchingTestDbContextFactory : IDesignTimeDbContextFactory<MatchingTestDbContext>
{
    public MatchingTestDbContext CreateDbContext(string[] args)
    {
        var basePath = Directory.GetCurrentDirectory();

        var configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile(Path.Combine(AppContext.BaseDirectory, "appsettings.json"), optional: true)
            .AddUserSecrets<MatchingTestDbContextFactory>(optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("MatchingTestDb");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'MatchingTestDb' was not found. " +
                "Set ConnectionStrings__MatchingTestDb as an environment variable, add it to User Secrets, or place appsettings.json in the working/output directory.");
        }

        var optionsBuilder = new DbContextOptionsBuilder<MatchingTestDbContext>();
        optionsBuilder.UseSqlServer(connectionString, sql => sql.CommandTimeout(180));

        return new MatchingTestDbContext(optionsBuilder.Options);
    }
}