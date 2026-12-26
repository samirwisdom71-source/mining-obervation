using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiningObservatory.DAL.Migrations
{
    /// <inheritdoc />
    public partial class isApproved : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "StudyCategories",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "Sections",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "News",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "MineralsProprty",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "MineralsIndustries",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "Minerals",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "MetricCards",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "GraphSet",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "Graphs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "GraphDataPoint",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "Category",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "StudyCategories");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "Sections");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "News");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "MineralsProprty");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "MineralsIndustries");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "Minerals");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "MetricCards");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "GraphSet");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "Graphs");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "GraphDataPoint");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "Category");
        }
    }
}
