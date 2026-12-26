using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MiningObservatory.DAL.Data;
using MiningObservatory.DAL.Helper;

#nullable disable

namespace MiningObservatory.DAL.Migrations
{
    /// <inheritdoc />
    [DbContext(typeof(ApplicationContext))]
    [Migration("20260716033000_Sprint1PermitMapContentRemediation")]
    public partial class Sprint1PermitMapContentRemediation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CategoryCode",
                table: "MetricCards",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Purpose",
                table: "MetricCards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PurposeEn",
                table: "MetricCards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReportingYear",
                table: "MetricCards",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DisplayOrder",
                table: "MetricCards",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "MetricCards",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<int>(
                name: "LayerType",
                table: "Companies",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // Idempotent: production may already have these tables from CmsSchemaBootstrap
            // or a hotfix script. CreateTable would throw "There is already an object named...".
            migrationBuilder.Sql(CmsSchemaBootstrap.EnsureSql);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "SiteContentAssets");
            migrationBuilder.DropTable(name: "UiLabelSettings");

            migrationBuilder.DropColumn(name: "CategoryCode", table: "MetricCards");
            migrationBuilder.DropColumn(name: "Purpose", table: "MetricCards");
            migrationBuilder.DropColumn(name: "PurposeEn", table: "MetricCards");
            migrationBuilder.DropColumn(name: "ReportingYear", table: "MetricCards");
            migrationBuilder.DropColumn(name: "DisplayOrder", table: "MetricCards");
            migrationBuilder.DropColumn(name: "IsActive", table: "MetricCards");
            migrationBuilder.DropColumn(name: "LayerType", table: "Companies");
        }
    }
}
