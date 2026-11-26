using Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Data;

public interface IIngestionDbContext
{
    DbSet<Article> Articles { get; }

    DbSet<Story> Stories { get; }

    DbSet<IngestionFile> IngestionFiles { get; }

    DbSet<GkgTheme> GkgThemes { get; }

    DbSet<ArticleThemes> ArticleThemes { get; }

    DatabaseFacade Database { get; }

    ChangeTracker ChangeTracker { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
