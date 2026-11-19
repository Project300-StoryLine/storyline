using Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Data;

public class MatchingTestDbContext : DbContext
{
    public MatchingTestDbContext(
        DbContextOptions<MatchingTestDbContext> options)
        : base(options)
    {
    }

    public DbSet<GkgRecord> GkgRecords => Set<GkgRecord>();
    public DbSet<RssArticle> RssArticles => Set<RssArticle>();
    public DbSet<IngestionFile> IngestionFiles => Set<IngestionFile>();
    public DbSet<Article> Articles => Set<Article>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure the GkgRecord entity.
        modelBuilder.Entity<GkgRecord>(entity =>
        {
            entity.HasKey(record => record.GkgRecordId);

            entity.Property(record => record.GkgRecordId)
                .HasMaxLength(100);

            entity.Property(record => record.SourceCommonName)
                .HasMaxLength(500);

            entity.Property(record => record.DocumentIdentifier)
                .HasMaxLength(2048);

            // Support filtering by record timestamp and publisher.
            entity.HasIndex(record => record.RecordTimestampUtc);
            entity.HasIndex(record => record.SourceCommonName);

            // DocumentIdentifier is deliberately not indexed directly
            // because its potential length exceeds SQL Server index limits.
        });

        // Configure the RssArticle entity.
        modelBuilder.Entity<RssArticle>(entity =>
        {
            entity.HasKey(record => record.Id);

            entity.Property(record => record.SourceName)
                .HasMaxLength(500);

            entity.Property(record => record.FeedUrl)
                .HasMaxLength(2048);

            entity.Property(record => record.Title)
                .HasMaxLength(1000);

            entity.Property(record => record.ArticleUrl)
                .HasMaxLength(2048);

            entity.Property(record => record.Author)
                .HasMaxLength(500);

            entity.Property(record => record.ImageUrl)
                .HasMaxLength(2048);

            // Support filtering RSS articles by publisher and publication date.
            entity.HasIndex(record => record.SourceName);
            entity.HasIndex(record => record.PublishedAtUtc);

            // ArticleUrl is deliberately not indexed directly.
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
    }
}
