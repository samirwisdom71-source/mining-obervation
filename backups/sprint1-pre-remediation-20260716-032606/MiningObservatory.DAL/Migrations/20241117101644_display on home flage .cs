using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiningObservatory.DAL.Migrations
{
    /// <inheritdoc />
    public partial class displayonhomeflage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "DisplayOnHomePage",
                table: "News",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisplayOnHomePage",
                table: "News");
        }
    }
}
