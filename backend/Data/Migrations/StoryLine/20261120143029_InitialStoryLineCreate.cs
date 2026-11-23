using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations.StoryLine
{
    /// <inheritdoc />
    public partial class InitialStoryLineCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EventRecords",
                columns: table => new
                {
                    GlobalEventId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Day = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: true),
                    Actor1Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor1Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor1CountryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor1KnownGroupCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor1EthnicCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor1Religion1Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor1Religion2Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor1Type1Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor1Type2Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor1Type3Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor2Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor2Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor2CountryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor2KnownGroupCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor2EthnicCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor2Religion1Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor2Religion2Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor2Type1Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor2Type2Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor2Type3Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsRootEvent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EventCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    EventBaseCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EventRootCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuadClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GoldsteinScale = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumMentions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumSources = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumArticles = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AvgTone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor1GeoType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor1GeoFullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor1GeoCountryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor2GeoType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor2GeoFullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor2GeoCountryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActionGeoType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActionGeoFullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActionGeoCountryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateAdded = table.Column<string>(type: "nvarchar(14)", maxLength: 14, nullable: true),
                    SourceUrl = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventRecords", x => x.GlobalEventId);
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
                name: "MentionRecords",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GlobalEventId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EventTimeDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MentionTimeDate = table.Column<string>(type: "nvarchar(14)", maxLength: 14, nullable: true),
                    MentionType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MentionSourceName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MentionIdentifier = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    SentenceId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor1CharOffset = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actor2CharOffset = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActionCharOffset = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InRawText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Confidence = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MentionDocLen = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MentionDocTone = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MentionRecords", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Stories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Embedding = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stories", x => x.Id);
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
                    SourceCollectionIdentifier = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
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
                    Extras = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Articles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Articles_Stories_StoryId",
                        column: x => x.StoryId,
                        principalTable: "Stories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Articles_RecordTimestampUtc",
                table: "Articles",
                column: "RecordTimestampUtc");

            migrationBuilder.CreateIndex(
                name: "IX_Articles_SourceCommonName",
                table: "Articles",
                column: "SourceCommonName");

            migrationBuilder.CreateIndex(
                name: "IX_Articles_StoryId",
                table: "Articles",
                column: "StoryId");

            migrationBuilder.CreateIndex(
                name: "IX_EventRecords_DateAdded",
                table: "EventRecords",
                column: "DateAdded");

            migrationBuilder.CreateIndex(
                name: "IX_EventRecords_Day",
                table: "EventRecords",
                column: "Day");

            migrationBuilder.CreateIndex(
                name: "IX_EventRecords_EventCode",
                table: "EventRecords",
                column: "EventCode");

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
                name: "IX_MentionRecords_GlobalEventId",
                table: "MentionRecords",
                column: "GlobalEventId");

            migrationBuilder.CreateIndex(
                name: "IX_MentionRecords_MentionSourceName",
                table: "MentionRecords",
                column: "MentionSourceName");

            migrationBuilder.CreateIndex(
                name: "IX_MentionRecords_MentionTimeDate",
                table: "MentionRecords",
                column: "MentionTimeDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Articles");

            migrationBuilder.DropTable(
                name: "EventRecords");

            migrationBuilder.DropTable(
                name: "IngestionFiles");

            migrationBuilder.DropTable(
                name: "MentionRecords");

            migrationBuilder.DropTable(
                name: "Stories");
        }
    }
}
