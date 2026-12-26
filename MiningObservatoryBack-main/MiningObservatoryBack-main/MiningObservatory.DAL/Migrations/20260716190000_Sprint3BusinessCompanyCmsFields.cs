using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MiningObservatory.DAL.Data;

#nullable disable

namespace MiningObservatory.DAL.Migrations
{
    [DbContext(typeof(ApplicationContext))]
    [Migration("20260716190000_Sprint3BusinessCompanyCmsFields")]
    public partial class Sprint3BusinessCompanyCmsFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF COL_LENGTH(N'dbo.Companies', N'CompanyNameEn') IS NULL
    ALTER TABLE dbo.Companies ADD CompanyNameEn nvarchar(max) NULL;
IF COL_LENGTH(N'dbo.Companies', N'WebsiteUrl') IS NULL
    ALTER TABLE dbo.Companies ADD WebsiteUrl nvarchar(512) NULL;
IF COL_LENGTH(N'dbo.Companies', N'ContactEmail') IS NULL
    ALTER TABLE dbo.Companies ADD ContactEmail nvarchar(256) NULL;
IF COL_LENGTH(N'dbo.Companies', N'ContactPhone') IS NULL
    ALTER TABLE dbo.Companies ADD ContactPhone nvarchar(64) NULL;
IF COL_LENGTH(N'dbo.Companies', N'IndustryAr') IS NULL
    ALTER TABLE dbo.Companies ADD IndustryAr nvarchar(256) NULL;
IF COL_LENGTH(N'dbo.Companies', N'IndustryEn') IS NULL
    ALTER TABLE dbo.Companies ADD IndustryEn nvarchar(256) NULL;
IF COL_LENGTH(N'dbo.Companies', N'ActivityAr') IS NULL
    ALTER TABLE dbo.Companies ADD ActivityAr nvarchar(max) NULL;
IF COL_LENGTH(N'dbo.Companies', N'ActivityEn') IS NULL
    ALTER TABLE dbo.Companies ADD ActivityEn nvarchar(max) NULL;
IF COL_LENGTH(N'dbo.Companies', N'LicenseInfoAr') IS NULL
    ALTER TABLE dbo.Companies ADD LicenseInfoAr nvarchar(max) NULL;
IF COL_LENGTH(N'dbo.Companies', N'LicenseInfoEn') IS NULL
    ALTER TABLE dbo.Companies ADD LicenseInfoEn nvarchar(max) NULL;
IF COL_LENGTH(N'dbo.Companies', N'DisplayOrder') IS NULL
    ALTER TABLE dbo.Companies ADD DisplayOrder int NOT NULL CONSTRAINT DF_Companies_DisplayOrder DEFAULT (0);
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Non-destructive down: leave columns in place for safety on shared DBs.
        }
    }
}
