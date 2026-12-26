using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MiningObservatory.DAL.Data;

#nullable disable

namespace MiningObservatory.DAL.Migrations
{
    [DbContext(typeof(ApplicationContext))]
    [Migration("20260716194500_Sprint31InvestmentKpiNullable")]
    public partial class Sprint31InvestmentKpiNullable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF COL_LENGTH(N'dbo.InvestmentOpportunities', N'TotalImports') IS NOT NULL
BEGIN
    ALTER TABLE dbo.InvestmentOpportunities ALTER COLUMN TotalImports nvarchar(max) NULL;
END
IF COL_LENGTH(N'dbo.InvestmentOpportunities', N'TotalExports') IS NOT NULL
BEGIN
    ALTER TABLE dbo.InvestmentOpportunities ALTER COLUMN TotalExports nvarchar(max) NULL;
END
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
UPDATE dbo.InvestmentOpportunities SET TotalImports = N'' WHERE TotalImports IS NULL;
UPDATE dbo.InvestmentOpportunities SET TotalExports = N'' WHERE TotalExports IS NULL;
ALTER TABLE dbo.InvestmentOpportunities ALTER COLUMN TotalImports nvarchar(max) NOT NULL;
ALTER TABLE dbo.InvestmentOpportunities ALTER COLUMN TotalExports nvarchar(max) NOT NULL;
");
        }
    }
}
