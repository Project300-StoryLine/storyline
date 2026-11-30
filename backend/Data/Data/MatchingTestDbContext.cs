using Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Data;

public class MatchingTestDbContext : DbContext, IIngestionDbContext
{
    public MatchingTestDbContext(
        DbContextOptions<MatchingTestDbContext> options)
        : base(options)
    {
    }

    public DbSet<Article> Articles => Set<Article>();
    public DbSet<Story> Stories => Set<Story>();
    public DbSet<IngestionFile> IngestionFiles => Set<IngestionFile>();
    public DbSet<GkgTheme> GkgThemes => Set<GkgTheme>();
    public DbSet<ArticleThemes> ArticleThemes => Set<ArticleThemes>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure the final Article entity.
        modelBuilder.Entity<Article>(entity =>
        {
            entity.HasKey(article => article.Id);

            entity.Property(article => article.Title)
                .IsRequired();

            entity.Property(article => article.Content);

            entity.Property(article => article.Link)
                .IsRequired();

            entity.Property(article => article.ImageUrl);

            entity.Property(article => article.Source)
                .IsRequired();

            entity.Property(article => article.Category)
                .IsRequired();

            entity.Property(article => article.Embedding);

            // Story relationship is reserved for future implementation.
            entity.Ignore(article => article.StoryId);
            entity.Ignore(article => article.Story);

            // Support filtering and sorting by article timestamps.
            entity.HasIndex(article => article.PubDate);
            entity.HasIndex(article => article.RecordTimestampUtc);
        });

        // Configure the IngestionFile entity.
        modelBuilder.Entity<IngestionFile>(entity =>
        {
            entity.HasKey(file => file.Id);

            entity.Property(file => file.FileName)
                .IsRequired()
                .HasMaxLength(260);

            entity.Property(file => file.DatasetType)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(file => file.SourcePath)
                .IsRequired()
                .HasMaxLength(1000);

            entity.Property(file => file.Status)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(file => file.Checksum)
                .HasMaxLength(128);

            entity.Property(file => file.ErrorMessage)
                .HasMaxLength(4000);

            // Prevent duplicate manifest entries for the same dataset file.
            entity.HasIndex(file => new
            {
                file.FileName,
                file.DatasetType
            }).IsUnique();

            entity.HasIndex(file => file.Status);
            entity.HasIndex(file => file.DatasetType);
        });

        // Configure the GkgTheme reference entity.
        modelBuilder.Entity<GkgTheme>(entity =>
        {
            entity.ToTable("GkgThemes");

            entity.HasKey(theme => theme.Code);

            entity.Property(theme => theme.Code)
                .HasMaxLength(256)
                .IsRequired();

            entity.Property(theme => theme.Label)
                .HasMaxLength(512)
                .IsRequired();
        });

        // Configure the ArticleThemes join entity.
        modelBuilder.Entity<ArticleThemes>(entity =>
        {
            entity.ToTable("ArticleThemes");

            // Composite primary key prevents duplicate theme associations.
            entity.HasKey(articleTheme => new
            {
                articleTheme.ArticleId,
                articleTheme.GkgThemeCode
            });

            entity.Property(articleTheme => articleTheme.GkgThemeCode)
                .HasMaxLength(256)
                .IsRequired();

            // Article relationship.
            entity.HasOne(articleTheme => articleTheme.Article)
                .WithMany(article => article.Themes)
                .HasForeignKey(articleTheme => articleTheme.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);

            // Theme relationship.
            entity.HasOne(articleTheme => articleTheme.GkgTheme)
                .WithMany(theme => theme.ArticleThemes)
                .HasForeignKey(articleTheme => articleTheme.GkgThemeCode)
                .OnDelete(DeleteBehavior.Restrict);

            // Support lookups of articles associated with a theme.
            entity.HasIndex(articleTheme => articleTheme.GkgThemeCode);
        });
    }
}
