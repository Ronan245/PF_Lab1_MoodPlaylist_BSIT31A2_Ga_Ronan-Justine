using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MoodPlaylistGenerator.Migrations
{
    /// <inheritdoc />
    public partial class AddLocalMediaSupport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "Songs",
                type: "TEXT",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "FileSizeBytes",
                table: "Songs",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocalFilePath",
                table: "Songs",
                type: "TEXT",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MediaType",
                table: "Songs",
                type: "TEXT",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileName",
                table: "Songs");

            migrationBuilder.DropColumn(
                name: "FileSizeBytes",
                table: "Songs");

            migrationBuilder.DropColumn(
                name: "LocalFilePath",
                table: "Songs");

            migrationBuilder.DropColumn(
                name: "MediaType",
                table: "Songs");
        }
    }
}
