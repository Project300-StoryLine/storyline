using Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Data;

public class StoryLineDbContext : DbContext, IIngestionDbContext
{

    public StoryLineDbContext()
    {

    }
    public StoryLineDbContext(DbContextOptions<StoryLineDbContext> options)
        : base(options)
    {
    }

    // Define DbSet properties for each entity.
    public DbSet<Article> Articles => Set<Article>();
    public DbSet<Story> Stories => Set<Story>();
    public DbSet<EventRecord> EventRecords => Set<EventRecord>();
    public DbSet<MentionRecord> MentionRecords => Set<MentionRecord>();
    public DbSet<IngestionFile> IngestionFiles => Set<IngestionFile>();
    public DbSet<GkgTheme> GkgThemes => Set<GkgTheme>();
    public DbSet<ArticleThemes> ArticleThemes => Set<ArticleThemes>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure the Article entity.
        modelBuilder.Entity<Article>(entity =>
        {
            entity.HasKey(article => article.Id);

            entity.Property(article => article.Title)
                .IsRequired();

            entity.Property(article => article.Content)
                .IsRequired();

            entity.Property(article => article.Link)
                .IsRequired();

            entity.Property(article => article.ImageUrl)
                .IsRequired();

            entity.Property(article => article.Source)
                .IsRequired();

            entity.Property(article => article.Category)
                .IsRequired();

            entity.Property(article => article.Embedding)
                .IsRequired(false);

            entity.Property(article => article.SourceCollectionIdentifier)
                .HasMaxLength(100);

            entity.Property(article => article.SourceCommonName)
                .HasMaxLength(500);

            entity.Property(article => article.DocumentIdentifier)
                .HasMaxLength(2048);

            // Support filtering articles by GDELT record timestamp and source.
            entity.HasIndex(article => article.RecordTimestampUtc);
            entity.HasIndex(article => article.SourceCommonName);
            entity.HasIndex(article => article.PubDate);

            // Configure the optional relationship between Article and Story.
            entity.HasOne(article => article.Story)
                .WithMany(story => story.Articles)
                .HasForeignKey(article => article.StoryId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Configure the Story entity.
        modelBuilder.Entity<Story>(entity =>
        {
            entity.HasKey(story => story.Id);

            entity.Property(story => story.Title)
                .IsRequired();

            entity.Property(story => story.Embedding)
                .IsRequired(false);
        });

        // Configure the EventRecord entity.
        modelBuilder.Entity<EventRecord>(entity =>
        {
            entity.HasKey(record => record.GlobalEventId);

            entity.Property(record => record.GlobalEventId)
                .HasMaxLength(100);

            entity.Property(record => record.Day)
                .HasMaxLength(8);

            entity.Property(record => record.EventCode)
                .HasMaxLength(10);

            entity.Property(record => record.DateAdded)
                .HasMaxLength(14);

            entity.Property(record => record.SourceUrl)
                .HasMaxLength(4000);

            // Support filtering by day, event code and date added.
            entity.HasIndex(record => record.Day);
            entity.HasIndex(record => record.EventCode);
            entity.HasIndex(record => record.DateAdded);
        });

        // Configure the MentionRecord entity.
        modelBuilder.Entity<MentionRecord>(entity =>
        {
            entity.HasKey(record => record.Id);

            entity.Property(record => record.GlobalEventId)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(record => record.MentionIdentifier)
                .HasMaxLength(4000);

            entity.Property(record => record.MentionTimeDate)
                .HasMaxLength(14);

            entity.Property(record => record.MentionSourceName)
                .HasMaxLength(500);

            // Support filtering by event, mention time and source name.
            entity.HasIndex(record => record.GlobalEventId);
            entity.HasIndex(record => record.MentionTimeDate);
            entity.HasIndex(record => record.MentionSourceName);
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

            // Support filtering manifest entries by status or dataset type.
            entity.HasIndex(file => file.Status);
            entity.HasIndex(file => file.DatasetType);
        });

        // Configure the GKG theme reference entity.
        modelBuilder.Entity<GkgTheme>(entity =>
        {
            entity.HasKey(theme => theme.Code);

            entity.Property(theme => theme.Code)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(theme => theme.Label)
                .IsRequired()
                .HasMaxLength(512);
        });

        // Configure the ArticleThemes many-to-many association entity.
        modelBuilder.Entity<ArticleThemes>(entity =>
        {
            entity.HasKey(association => new
            {
                association.ArticleId,
                association.GkgThemeCode
            });

            entity.Property(association => association.GkgThemeCode)
                .IsRequired()
                .HasMaxLength(256);

            entity.HasOne(association => association.Article)
                .WithMany(article => article.Themes)
                .HasForeignKey(association => association.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(association => association.GkgTheme)
                .WithMany(theme => theme.ArticleThemes)
                .HasForeignKey(association => association.GkgThemeCode)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(association => association.GkgThemeCode);
        });
    }


}
