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
    public DbSet<IngestionFile> IngestionFiles => Set<IngestionFile>();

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
    }
}
