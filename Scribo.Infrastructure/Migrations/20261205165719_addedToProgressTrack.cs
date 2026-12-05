using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Scribo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addedToProgressTrack : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Progress",
                table: "LectureRecords",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ProgressMessage",
                table: "LectureRecords",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Progress",
                table: "LectureRecords");

            migrationBuilder.DropColumn(
                name: "ProgressMessage",
                table: "LectureRecords");
        }
    }
}
