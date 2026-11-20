using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTemporaryIngestionTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GkgRecords");

            migrationBuilder.DropTable(
                name: "RssArticles");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GkgRecords",
                columns: table => new
                {
                    GkgRecordId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AllNames = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Amounts = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Counts = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Dates = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DocumentIdentifier = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    Extras = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gcam = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Locations = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Quotations = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RecordTimestampUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RelatedImages = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SharingImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SocialImageEmbeds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SocialVideoEmbeds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SourceCollectionIdentifier = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SourceCommonName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    V2Organizations = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    V2Persons = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    V2Themes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    V2Tone = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GkgRecords", x => x.GkgRecordId);
                });

            migrationBuilder.CreateTable(
                name: "RssArticles",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArticleUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    Author = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FeedUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    PublishedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RetrievedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SourceName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RssArticles", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GkgRecords_RecordTimestampUtc",
                table: "GkgRecords",
                column: "RecordTimestampUtc");

            migrationBuilder.CreateIndex(
                name: "IX_GkgRecords_SourceCommonName",
                table: "GkgRecords",
                column: "SourceCommonName");

            migrationBuilder.CreateIndex(
                name: "IX_RssArticles_PublishedAtUtc",
                table: "RssArticles",
                column: "PublishedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_RssArticles_SourceName",
                table: "RssArticles",
                column: "SourceName");
        }
    }
}
