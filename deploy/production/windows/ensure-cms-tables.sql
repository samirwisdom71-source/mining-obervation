-- Production hotfix: Sprint 1–3 schema missing from MiningObservatoryV1.
-- Safe to re-run. Does not drop data.
-- Re-run this same file after the SiteContentAssets error — it now adds MetricCards columns too.
--
-- sqlcmd -S YOUR_SQL_HOST -d MiningObservatoryV1 -E -i ensure-cms-tables.sql

IF OBJECT_ID(N'dbo.SiteContentAssets', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SiteContentAssets
    (
        Id int IDENTITY(1,1) NOT NULL,
        [Key] nvarchar(450) NOT NULL,
        ImageFileName nvarchar(max) NULL,
        AltTextAr nvarchar(max) NOT NULL,
        AltTextEn nvarchar(max) NOT NULL,
        FallbackImageFileName nvarchar(max) NULL,
        RequiresOfficialAsset bit NOT NULL,
        ContentNotes nvarchar(max) NULL,
        DisplayOrder int NOT NULL,
        IsActive bit NOT NULL,
        CreatedBy nvarchar(max) NULL,
        CreatedDate datetime2 NOT NULL,
        LastModifiedBy nvarchar(max) NULL,
        LastModifiedDate datetime2 NULL,
        IsDeleted bit NOT NULL,
        IsApproved bit NOT NULL,
        CONSTRAINT PK_SiteContentAssets PRIMARY KEY (Id)
    );
    CREATE UNIQUE INDEX IX_SiteContentAssets_Key ON dbo.SiteContentAssets ([Key]);
END

IF OBJECT_ID(N'dbo.UiLabelSettings', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.UiLabelSettings
    (
        Id int IDENTITY(1,1) NOT NULL,
        [Key] nvarchar(450) NOT NULL,
        LabelAr nvarchar(max) NOT NULL,
        LabelEn nvarchar(max) NOT NULL,
        DescriptionAr nvarchar(max) NULL,
        DescriptionEn nvarchar(max) NULL,
        RequiresDepartmentApproval bit NOT NULL,
        IsActive bit NOT NULL,
        CreatedBy nvarchar(max) NULL,
        CreatedDate datetime2 NOT NULL,
        LastModifiedBy nvarchar(max) NULL,
        LastModifiedDate datetime2 NULL,
        IsDeleted bit NOT NULL,
        IsApproved bit NOT NULL,
        CONSTRAINT PK_UiLabelSettings PRIMARY KEY (Id)
    );
    CREATE UNIQUE INDEX IX_UiLabelSettings_Key ON dbo.UiLabelSettings ([Key]);
END

IF COL_LENGTH(N'dbo.MetricCards', N'CategoryCode') IS NULL
    ALTER TABLE dbo.MetricCards ADD CategoryCode nvarchar(64) NULL;
IF COL_LENGTH(N'dbo.MetricCards', N'Purpose') IS NULL
    ALTER TABLE dbo.MetricCards ADD Purpose nvarchar(max) NULL;
IF COL_LENGTH(N'dbo.MetricCards', N'PurposeEn') IS NULL
    ALTER TABLE dbo.MetricCards ADD PurposeEn nvarchar(max) NULL;
IF COL_LENGTH(N'dbo.MetricCards', N'ReportingYear') IS NULL
    ALTER TABLE dbo.MetricCards ADD ReportingYear int NULL;
IF COL_LENGTH(N'dbo.MetricCards', N'DisplayOrder') IS NULL
    ALTER TABLE dbo.MetricCards ADD DisplayOrder int NOT NULL CONSTRAINT DF_MetricCards_DisplayOrder DEFAULT (0);
IF COL_LENGTH(N'dbo.MetricCards', N'IsActive') IS NULL
    ALTER TABLE dbo.MetricCards ADD IsActive bit NOT NULL CONSTRAINT DF_MetricCards_IsActive DEFAULT (1);

IF COL_LENGTH(N'dbo.Companies', N'LayerType') IS NULL
    ALTER TABLE dbo.Companies ADD LayerType int NOT NULL CONSTRAINT DF_Companies_LayerType DEFAULT (0);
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

IF COL_LENGTH(N'dbo.StudyAttachment', N'ContentType') IS NULL
    ALTER TABLE dbo.StudyAttachment ADD ContentType nvarchar(max) NULL;
IF COL_LENGTH(N'dbo.StudyAttachment', N'FileSizeBytes') IS NULL
    ALTER TABLE dbo.StudyAttachment ADD FileSizeBytes bigint NULL;
IF COL_LENGTH(N'dbo.StudyAttachment', N'PublicationStatus') IS NULL
    ALTER TABLE dbo.StudyAttachment ADD PublicationStatus int NOT NULL CONSTRAINT DF_StudyAttachment_PublicationStatus DEFAULT (0);
IF COL_LENGTH(N'dbo.StudyAttachment', N'PublishedPdfPath') IS NULL
    ALTER TABLE dbo.StudyAttachment ADD PublishedPdfPath nvarchar(max) NULL;
IF COL_LENGTH(N'dbo.StudyAttachment', N'RequiresPdfConversion') IS NULL
    ALTER TABLE dbo.StudyAttachment ADD RequiresPdfConversion bit NOT NULL CONSTRAINT DF_StudyAttachment_RequiresPdfConversion DEFAULT (0);
IF COL_LENGTH(N'dbo.StudyAttachment', N'Visible') IS NULL
    ALTER TABLE dbo.StudyAttachment ADD Visible bit NOT NULL CONSTRAINT DF_StudyAttachment_Visible DEFAULT (1);

IF COL_LENGTH(N'dbo.Minerals', N'Approved') IS NULL
    ALTER TABLE dbo.Minerals ADD Approved bit NOT NULL CONSTRAINT DF_Minerals_Approved DEFAULT (0);
IF COL_LENGTH(N'dbo.Minerals', N'DisplayOrder') IS NULL
    ALTER TABLE dbo.Minerals ADD DisplayOrder int NOT NULL CONSTRAINT DF_Minerals_DisplayOrder DEFAULT (0);
IF COL_LENGTH(N'dbo.Minerals', N'GeologicalDescriptionAr') IS NULL
    ALTER TABLE dbo.Minerals ADD GeologicalDescriptionAr nvarchar(max) NULL;
IF COL_LENGTH(N'dbo.Minerals', N'GeologicalDescriptionEn') IS NULL
    ALTER TABLE dbo.Minerals ADD GeologicalDescriptionEn nvarchar(max) NULL;
IF COL_LENGTH(N'dbo.Minerals', N'LastReviewed') IS NULL
    ALTER TABLE dbo.Minerals ADD LastReviewed datetime2 NULL;
IF COL_LENGTH(N'dbo.Minerals', N'LocationDescriptionAr') IS NULL
    ALTER TABLE dbo.Minerals ADD LocationDescriptionAr nvarchar(max) NULL;
IF COL_LENGTH(N'dbo.Minerals', N'LocationDescriptionEn') IS NULL
    ALTER TABLE dbo.Minerals ADD LocationDescriptionEn nvarchar(max) NULL;
IF COL_LENGTH(N'dbo.Minerals', N'MapReference') IS NULL
    ALTER TABLE dbo.Minerals ADD MapReference nvarchar(max) NULL;
IF COL_LENGTH(N'dbo.Minerals', N'ReferenceSource') IS NULL
    ALTER TABLE dbo.Minerals ADD ReferenceSource nvarchar(max) NULL;
IF COL_LENGTH(N'dbo.Minerals', N'Status') IS NULL
    ALTER TABLE dbo.Minerals ADD Status nvarchar(max) NULL;
IF COL_LENGTH(N'dbo.Minerals', N'ThumbnailImage') IS NULL
    ALTER TABLE dbo.Minerals ADD ThumbnailImage nvarchar(max) NULL;
IF COL_LENGTH(N'dbo.Minerals', N'VerifiedBy') IS NULL
    ALTER TABLE dbo.Minerals ADD VerifiedBy nvarchar(max) NULL;
IF COL_LENGTH(N'dbo.Minerals', N'Visible') IS NULL
    ALTER TABLE dbo.Minerals ADD Visible bit NOT NULL CONSTRAINT DF_Minerals_Visible DEFAULT (1);

IF OBJECT_ID(N'dbo.MineralImages', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MineralImages
    (
        Id int IDENTITY(1,1) NOT NULL,
        MineralId int NOT NULL,
        ImagePath nvarchar(max) NOT NULL,
        AltTextAr nvarchar(max) NULL,
        AltTextEn nvarchar(max) NULL,
        IsMain bit NOT NULL,
        IsThumbnail bit NOT NULL,
        Visible bit NOT NULL,
        DisplayOrder int NOT NULL,
        CreatedBy nvarchar(max) NULL,
        CreatedDate datetime2 NOT NULL,
        LastModifiedBy nvarchar(max) NULL,
        LastModifiedDate datetime2 NULL,
        IsDeleted bit NOT NULL,
        IsApproved bit NOT NULL,
        CONSTRAINT PK_MineralImages PRIMARY KEY (Id),
        CONSTRAINT FK_MineralImages_Minerals_MineralId FOREIGN KEY (MineralId) REFERENCES dbo.Minerals (Id) ON DELETE CASCADE
    );
    CREATE INDEX IX_MineralImages_MineralId ON dbo.MineralImages (MineralId);
END

IF OBJECT_ID(N'dbo.MineralLocations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MineralLocations
    (
        Id int IDENTITY(1,1) NOT NULL,
        MineralId int NOT NULL,
        LocationDescriptionAr nvarchar(max) NULL,
        LocationDescriptionEn nvarchar(max) NULL,
        GisReference nvarchar(max) NULL,
        MapLayer nvarchar(max) NULL,
        Governorate nvarchar(max) NULL,
        Region nvarchar(max) NULL,
        Latitude decimal(9,6) NULL,
        Longitude decimal(9,6) NULL,
        GeoJson nvarchar(max) NULL,
        ReferenceSource nvarchar(max) NULL,
        VerifiedBy nvarchar(max) NULL,
        LastReviewed datetime2 NULL,
        Approved bit NOT NULL,
        Visible bit NOT NULL,
        DisplayOrder int NOT NULL,
        CreatedBy nvarchar(max) NULL,
        CreatedDate datetime2 NOT NULL,
        LastModifiedBy nvarchar(max) NULL,
        LastModifiedDate datetime2 NULL,
        IsDeleted bit NOT NULL,
        IsApproved bit NOT NULL,
        CONSTRAINT PK_MineralLocations PRIMARY KEY (Id),
        CONSTRAINT FK_MineralLocations_Minerals_MineralId FOREIGN KEY (MineralId) REFERENCES dbo.Minerals (Id) ON DELETE CASCADE
    );
    CREATE INDEX IX_MineralLocations_MineralId ON dbo.MineralLocations (MineralId);
END

IF OBJECT_ID(N'dbo.MineralOreGrades', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MineralOreGrades
    (
        Id int IDENTITY(1,1) NOT NULL,
        MineralId int NOT NULL,
        OreGrade nvarchar(max) NOT NULL,
        Unit nvarchar(max) NOT NULL,
        Source nvarchar(max) NULL,
        VerifiedDate datetime2 NULL,
        Approved bit NOT NULL,
        Visible bit NOT NULL,
        DisplayOrder int NOT NULL,
        CreatedBy nvarchar(max) NULL,
        CreatedDate datetime2 NOT NULL,
        LastModifiedBy nvarchar(max) NULL,
        LastModifiedDate datetime2 NULL,
        IsDeleted bit NOT NULL,
        IsApproved bit NOT NULL,
        CONSTRAINT PK_MineralOreGrades PRIMARY KEY (Id),
        CONSTRAINT FK_MineralOreGrades_Minerals_MineralId FOREIGN KEY (MineralId) REFERENCES dbo.Minerals (Id) ON DELETE CASCADE
    );
    CREATE INDEX IX_MineralOreGrades_MineralId ON dbo.MineralOreGrades (MineralId);
END

IF COL_LENGTH(N'dbo.InvestmentOpportunities', N'TotalImports') IS NOT NULL
    ALTER TABLE dbo.InvestmentOpportunities ALTER COLUMN TotalImports nvarchar(max) NULL;
IF COL_LENGTH(N'dbo.InvestmentOpportunities', N'TotalExports') IS NOT NULL
    ALTER TABLE dbo.InvestmentOpportunities ALTER COLUMN TotalExports nvarchar(max) NULL;

IF NOT EXISTS (SELECT 1 FROM dbo.SiteContentAssets WHERE [Key] = N'about-observatory-image')
BEGIN
    INSERT INTO dbo.SiteContentAssets
        ([Key], ImageFileName, AltTextAr, AltTextEn, FallbackImageFileName, RequiresOfficialAsset, ContentNotes, DisplayOrder, IsActive, CreatedDate, IsDeleted, IsApproved)
    VALUES
        (N'about-observatory-image', NULL, N'صورة عن مرصد الفجيرة التعديني (بانتظار أصل معتمد من المؤسسة)', N'About Fujairah Mining Observatory image (pending FNRC-approved asset)', N'home-research-illustration.svg', 1, N'Requires official FNRC-provided Fujairah photograph. Do not publish unverified stock imagery.', 0, 1, SYSUTCDATETIME(), 0, 0);
END

IF NOT EXISTS (SELECT 1 FROM dbo.UiLabelSettings WHERE [Key] = N'kpi-transactions-label')
BEGIN
    INSERT INTO dbo.UiLabelSettings
        ([Key], LabelAr, LabelEn, DescriptionAr, DescriptionEn, RequiresDepartmentApproval, IsActive, CreatedDate, IsDeleted, IsApproved)
    VALUES
        (N'kpi-transactions-label', N'مؤشر تشغيلي', N'Operational indicator', N'عنوان محايد بانتظار اعتماد دائرة التعدين لبديل عن Transactions', N'Neutral label pending Mining Department approval to replace ambiguous Transactions wording', 1, 1, SYSUTCDATETIME(), 0, 0);
END

SELECT
    COL_LENGTH(N'dbo.MetricCards', N'CategoryCode') AS CategoryCode,
    COL_LENGTH(N'dbo.MetricCards', N'Purpose') AS Purpose,
    COL_LENGTH(N'dbo.MetricCards', N'PurposeEn') AS PurposeEn,
    COL_LENGTH(N'dbo.MetricCards', N'ReportingYear') AS ReportingYear,
    COL_LENGTH(N'dbo.MetricCards', N'DisplayOrder') AS DisplayOrder,
    COL_LENGTH(N'dbo.MetricCards', N'IsActive') AS IsActive,
    COL_LENGTH(N'dbo.Companies', N'LayerType') AS LayerType;
