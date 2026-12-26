using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiningObservatory.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddEnTOSection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DescriptionEn",
                table: "Sections",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TitleEn",
                table: "Sections",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TitleEn",
                table: "SectionNumber",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MainTitleEn",
                table: "MetricCards",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SubtitleEn",
                table: "MetricCards",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TitleEn",
                table: "Graphs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameEn",
                table: "GraphDataPoint",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DescriptionEn",
                table: "Sections");

            migrationBuilder.DropColumn(
                name: "TitleEn",
                table: "Sections");

            migrationBuilder.DropColumn(
                name: "TitleEn",
                table: "SectionNumber");

            migrationBuilder.DropColumn(
                name: "MainTitleEn",
                table: "MetricCards");

            migrationBuilder.DropColumn(
                name: "SubtitleEn",
                table: "MetricCards");

            migrationBuilder.DropColumn(
                name: "TitleEn",
                table: "Graphs");

            migrationBuilder.DropColumn(
                name: "NameEn",
                table: "GraphDataPoint");
        }
    }
}
