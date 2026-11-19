using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class AddArticleTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {                      
            migrationBuilder.CreateTable(
                name: "Story",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Embedding = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Story", x => x.Id);
                });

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
                    V2Counts = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Themes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    V2Themes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Locations = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    V2Locations = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Persons = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    V2Persons = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Organizations = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    TranslationInfo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Extras = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Articles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Articles_Story_StoryId",
                        column: x => x.StoryId,
                        principalTable: "Story",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Articles_StoryId",
                table: "Articles",
                column: "StoryId");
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

            migrationBuilder.DropTable(
                name: "Story");
        }
    }
}
