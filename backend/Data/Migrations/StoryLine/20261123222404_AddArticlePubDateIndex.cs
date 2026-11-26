using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations.StoryLine
{
    /// <inheritdoc />
    public partial class AddArticlePubDateIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Articles_PubDate",
                table: "Articles",
                column: "PubDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Articles_PubDate",
                table: "Articles");
        }
    }
}
