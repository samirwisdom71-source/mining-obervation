using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiningObservatory.DAL.Migrations
{
    /// <inheritdoc />
    public partial class titleRename : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Titel",
                table: "MineralsIndustries",
                newName: "Title");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Title",
                table: "MineralsIndustries",
                newName: "Titel");
        }
    }
}
