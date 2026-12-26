using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiningObservatory.DAL.Migrations
{
    /// <inheritdoc />
    public partial class Sprint2MineralStudyRemediation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "StudyAttachment",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "FileSizeBytes",
                table: "StudyAttachment",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PublicationStatus",
                table: "StudyAttachment",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "PublishedPdfPath",
                table: "StudyAttachment",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresPdfConversion",
                table: "StudyAttachment",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Visible",
                table: "StudyAttachment",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Approved",
                table: "Minerals",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "DisplayOrder",
                table: "Minerals",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "GeologicalDescriptionAr",
                table: "Minerals",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeologicalDescriptionEn",
                table: "Minerals",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastReviewed",
                table: "Minerals",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationDescriptionAr",
                table: "Minerals",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationDescriptionEn",
                table: "Minerals",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MapReference",
                table: "Minerals",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferenceSource",
                table: "Minerals",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Minerals",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ThumbnailImage",
                table: "Minerals",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VerifiedBy",
                table: "Minerals",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Visible",
                table: "Minerals",
                type: "bit",
                nullable: false,
                defaultValue: false);

            // NOTE: The dbo.Companies columns (ActivityAr/En, CompanyNameEn, ContactEmail,
            // ContactPhone, DisplayOrder, IndustryAr/En, LicenseInfoAr/En, WebsiteUrl) were
            // already created by the applied Sprint 3 migration
            // (20260716190000_Sprint3BusinessCompanyCmsFields) using idempotent raw SQL, which
            // did not update the model snapshot. Those AddColumn operations were intentionally
            // removed here to avoid duplicate-column errors; the regenerated snapshot still
            // records them so the EF model, snapshot, and database stay consistent.

            migrationBuilder.CreateTable(
                name: "MineralImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MineralId = table.Column<int>(type: "int", nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AltTextAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AltTextEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsMain = table.Column<bool>(type: "bit", nullable: false),
                    IsThumbnail = table.Column<bool>(type: "bit", nullable: false),
                    Visible = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MineralImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MineralImages_Minerals_MineralId",
                        column: x => x.MineralId,
                        principalTable: "Minerals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MineralLocations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MineralId = table.Column<int>(type: "int", nullable: false),
                    LocationDescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocationDescriptionEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GisReference = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MapLayer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Governorate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Region = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Latitude = table.Column<decimal>(type: "decimal(9,6)", nullable: true),
                    Longitude = table.Column<decimal>(type: "decimal(9,6)", nullable: true),
                    GeoJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReferenceSource = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VerifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastReviewed = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Approved = table.Column<bool>(type: "bit", nullable: false),
                    Visible = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MineralLocations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MineralLocations_Minerals_MineralId",
                        column: x => x.MineralId,
                        principalTable: "Minerals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MineralOreGrades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MineralId = table.Column<int>(type: "int", nullable: false),
                    OreGrade = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Source = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VerifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Approved = table.Column<bool>(type: "bit", nullable: false),
                    Visible = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MineralOreGrades", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MineralOreGrades_Minerals_MineralId",
                        column: x => x.MineralId,
                        principalTable: "Minerals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MineralImages_MineralId",
                table: "MineralImages",
                column: "MineralId");

            migrationBuilder.CreateIndex(
                name: "IX_MineralLocations_MineralId",
                table: "MineralLocations",
                column: "MineralId");

            migrationBuilder.CreateIndex(
                name: "IX_MineralOreGrades_MineralId",
                table: "MineralOreGrades",
                column: "MineralId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MineralImages");

            migrationBuilder.DropTable(
                name: "MineralLocations");

            migrationBuilder.DropTable(
                name: "MineralOreGrades");

            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "StudyAttachment");

            migrationBuilder.DropColumn(
                name: "FileSizeBytes",
                table: "StudyAttachment");

            migrationBuilder.DropColumn(
                name: "PublicationStatus",
                table: "StudyAttachment");

            migrationBuilder.DropColumn(
                name: "PublishedPdfPath",
                table: "StudyAttachment");

            migrationBuilder.DropColumn(
                name: "RequiresPdfConversion",
                table: "StudyAttachment");

            migrationBuilder.DropColumn(
                name: "Visible",
                table: "StudyAttachment");

            migrationBuilder.DropColumn(
                name: "Approved",
                table: "Minerals");

            migrationBuilder.DropColumn(
                name: "DisplayOrder",
                table: "Minerals");

            migrationBuilder.DropColumn(
                name: "GeologicalDescriptionAr",
                table: "Minerals");

            migrationBuilder.DropColumn(
                name: "GeologicalDescriptionEn",
                table: "Minerals");

            migrationBuilder.DropColumn(
                name: "LastReviewed",
                table: "Minerals");

            migrationBuilder.DropColumn(
                name: "LocationDescriptionAr",
                table: "Minerals");

            migrationBuilder.DropColumn(
                name: "LocationDescriptionEn",
                table: "Minerals");

            migrationBuilder.DropColumn(
                name: "MapReference",
                table: "Minerals");

            migrationBuilder.DropColumn(
                name: "ReferenceSource",
                table: "Minerals");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Minerals");

            migrationBuilder.DropColumn(
                name: "ThumbnailImage",
                table: "Minerals");

            migrationBuilder.DropColumn(
                name: "VerifiedBy",
                table: "Minerals");

            migrationBuilder.DropColumn(
                name: "Visible",
                table: "Minerals");

            // Companies columns are owned by the Sprint 3 migration; not reverted here.
        }
    }
}
