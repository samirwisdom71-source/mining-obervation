using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiningObservatory.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddExtraDetailToooInvestmentOpportunity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SubTitleEn",
                table: "InvestmentOpportunities",
                newName: "ExtraDetailsEn");

            migrationBuilder.RenameColumn(
                name: "SubTitle",
                table: "InvestmentOpportunities",
                newName: "ExtraDetails");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ExtraDetailsEn",
                table: "InvestmentOpportunities",
                newName: "SubTitleEn");

            migrationBuilder.RenameColumn(
                name: "ExtraDetails",
                table: "InvestmentOpportunities",
                newName: "SubTitle");
        }
    }
}
