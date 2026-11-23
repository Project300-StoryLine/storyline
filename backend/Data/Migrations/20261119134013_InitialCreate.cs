using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Articles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Link = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PubDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IngestDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Source = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Embedding = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RecordTimestampUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SourceCollectionIdentifier = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SourceCommonName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DocumentIdentifier = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Counts = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    V2Themes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Locations = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    V2Persons = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    V2Organizations = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    V2Tone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Dates = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gcam = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SharingImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RelatedImages = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SocialImageEmbeds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SocialVideoEmbeds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Quotations = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AllNames = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Amounts = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Extras = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Articles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GkgRecords",
                columns: table => new
                {
                    GkgRecordId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RecordTimestampUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SourceCollectionIdentifier = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SourceCommonName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DocumentIdentifier = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    Counts = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    V2Themes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Locations = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    V2Persons = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    V2Organizations = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    V2Tone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Dates = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gcam = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SharingImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RelatedImages = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SocialImageEmbeds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SocialVideoEmbeds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Quotations = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AllNames = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Amounts = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Extras = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GkgRecords", x => x.GkgRecordId);
                });

            migrationBuilder.CreateTable(
                name: "IngestionFiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileName = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: false),
                    DatasetType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SourcePath = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Checksum = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RecordsScanned = table.Column<long>(type: "bigint", nullable: false),
                    RecordsImported = table.Column<long>(type: "bigint", nullable: false),
                    RecordsSkipped = table.Column<long>(type: "bigint", nullable: false),
                    StartedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProcessingDurationSeconds = table.Column<double>(type: "float", nullable: true),
                    ErrorMessage = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IngestionFiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RssArticles",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SourceName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FeedUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ArticleUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    PublishedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Author = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    RetrievedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RssArticles", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Articles_PubDate",
                table: "Articles",
                column: "PubDate");

            migrationBuilder.CreateIndex(
                name: "IX_Articles_RecordTimestampUtc",
                table: "Articles",
                column: "RecordTimestampUtc");

            migrationBuilder.CreateIndex(
                name: "IX_GkgRecords_RecordTimestampUtc",
                table: "GkgRecords",
                column: "RecordTimestampUtc");

            migrationBuilder.CreateIndex(
                name: "IX_GkgRecords_SourceCommonName",
                table: "GkgRecords",
                column: "SourceCommonName");

            migrationBuilder.CreateIndex(
                name: "IX_IngestionFiles_DatasetType",
                table: "IngestionFiles",
                column: "DatasetType");

            migrationBuilder.CreateIndex(
                name: "IX_IngestionFiles_FileName_DatasetType",
                table: "IngestionFiles",
                columns: new[] { "FileName", "DatasetType" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IngestionFiles_Status",
                table: "IngestionFiles",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_RssArticles_PublishedAtUtc",
                table: "RssArticles",
                column: "PublishedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_RssArticles_SourceName",
                table: "RssArticles",
                column: "SourceName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Articles");

            migrationBuilder.DropTable(
                name: "GkgRecords");

            migrationBuilder.DropTable(
                name: "IngestionFiles");

            migrationBuilder.DropTable(
                name: "RssArticles");
        }
    }
}
