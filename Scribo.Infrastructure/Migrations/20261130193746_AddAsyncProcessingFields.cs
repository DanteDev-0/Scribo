using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Scribo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAsyncProcessingFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "FormattedNotes",
                table: "LectureRecords",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "AudioPath",
                table: "LectureRecords",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedAt",
                table: "LectureRecords",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ErrorMessage",
                table: "LectureRecords",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RawTranscript",
                table: "LectureRecords",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "LectureRecords",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AudioPath",
                table: "LectureRecords");

            migrationBuilder.DropColumn(
                name: "CompletedAt",
                table: "LectureRecords");

            migrationBuilder.DropColumn(
                name: "ErrorMessage",
                table: "LectureRecords");

            migrationBuilder.DropColumn(
                name: "RawTranscript",
                table: "LectureRecords");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "LectureRecords");

            migrationBuilder.AlterColumn<string>(
                name: "FormattedNotes",
                table: "LectureRecords",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
