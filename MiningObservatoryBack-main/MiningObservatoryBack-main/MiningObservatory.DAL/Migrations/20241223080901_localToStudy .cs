using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiningObservatory.DAL.Migrations
{
    /// <inheritdoc />
    public partial class localToStudy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BodyEn",
                table: "Study",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StudyNameEn",
                table: "Study",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BodyEn",
                table: "Study");

            migrationBuilder.DropColumn(
                name: "StudyNameEn",
                table: "Study");
        }
    }
}
