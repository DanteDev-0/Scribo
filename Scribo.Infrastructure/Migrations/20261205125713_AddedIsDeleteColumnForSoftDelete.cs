using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Scribo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedIsDeleteColumnForSoftDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "LectureRecords",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "LectureRecords");
        }
    }
}
