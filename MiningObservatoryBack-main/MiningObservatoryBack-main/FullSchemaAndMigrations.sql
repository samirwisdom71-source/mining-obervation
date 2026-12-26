IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [AspNetRoles] (
    [Id] nvarchar(450) NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [AspNetUsers] (
    [Id] nvarchar(450) NOT NULL,
    [UserName] nvarchar(256) NULL,
    [NormalizedUserName] nvarchar(256) NULL,
    [Email] nvarchar(256) NULL,
    [NormalizedEmail] nvarchar(256) NULL,
    [EmailConfirmed] bit NOT NULL,
    [PasswordHash] nvarchar(max) NULL,
    [SecurityStamp] nvarchar(max) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [LockoutEnd] datetimeoffset NULL,
    [LockoutEnabled] bit NOT NULL,
    [AccessFailedCount] int NOT NULL,
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Category] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Slug] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL,
    [DisplayOrder] int NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [LastModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_Category] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [AspNetRoleClaims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserClaims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserLogins] (
    [LoginProvider] nvarchar(450) NOT NULL,
    [ProviderKey] nvarchar(450) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserRoles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserTokens] (
    [UserId] nvarchar(450) NOT NULL,
    [LoginProvider] nvarchar(450) NOT NULL,
    [Name] nvarchar(450) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [News] (
    [Id] int NOT NULL IDENTITY,
    [Content] nvarchar(max) NOT NULL,
    [Author] nvarchar(max) NOT NULL,
    [PublishedDate] datetime2 NOT NULL,
    [Summary] nvarchar(max) NOT NULL,
    [ImageUrl] nvarchar(max) NOT NULL,
    [IsPublished] bit NOT NULL,
    [ViewCount] int NOT NULL,
    [categoryId] int NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [LastModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_News] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_News_Category_categoryId] FOREIGN KEY ([categoryId]) REFERENCES [Category] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
GO

CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;
GO

CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
GO

CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
GO

CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
GO

CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
GO

CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
GO

CREATE INDEX [IX_News_categoryId] ON [News] ([categoryId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241113081438_init', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'NormalizedName', N'ConcurrencyStamp') AND [object_id] = OBJECT_ID(N'[AspNetRoles]'))
    SET IDENTITY_INSERT [AspNetRoles] ON;
INSERT INTO [AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp])
VALUES (N'eb876fe8-be59-454c-9869-5e5706e0d768', N'Company', N'COMPANY', N'3cc10b45-5861-412a-9165-68ee150fa47e');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'NormalizedName', N'ConcurrencyStamp') AND [object_id] = OBJECT_ID(N'[AspNetRoles]'))
    SET IDENTITY_INSERT [AspNetRoles] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'NormalizedName', N'ConcurrencyStamp') AND [object_id] = OBJECT_ID(N'[AspNetRoles]'))
    SET IDENTITY_INSERT [AspNetRoles] ON;
INSERT INTO [AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp])
VALUES (N'dffe33dc-0177-4a9a-b3b8-851a36e9f7df', N'DataEntry', N'DATAENTRY', N'3a67ffbb-6632-4197-8635-6f663685b1ae');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'NormalizedName', N'ConcurrencyStamp') AND [object_id] = OBJECT_ID(N'[AspNetRoles]'))
    SET IDENTITY_INSERT [AspNetRoles] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'NormalizedName', N'ConcurrencyStamp') AND [object_id] = OBJECT_ID(N'[AspNetRoles]'))
    SET IDENTITY_INSERT [AspNetRoles] ON;
INSERT INTO [AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp])
VALUES (N'fb622774-d653-49c2-a788-5adcbd126758', N'AccountManager', N'ACCOUNTMANAGER', N'7aa837ae-3524-46d3-8e84-0cc128755d16');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'NormalizedName', N'ConcurrencyStamp') AND [object_id] = OBJECT_ID(N'[AspNetRoles]'))
    SET IDENTITY_INSERT [AspNetRoles] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'NormalizedName', N'ConcurrencyStamp') AND [object_id] = OBJECT_ID(N'[AspNetRoles]'))
    SET IDENTITY_INSERT [AspNetRoles] ON;
INSERT INTO [AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp])
VALUES (N'b6991363-1d86-47b8-be62-4d1c94e5d1f4', N'Admin', N'ADMIN', N'91ca3efb-2d68-4881-a0b7-aa89dc737753');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'NormalizedName', N'ConcurrencyStamp') AND [object_id] = OBJECT_ID(N'[AspNetRoles]'))
    SET IDENTITY_INSERT [AspNetRoles] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241113083642_Roles', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [News] ADD [Title] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241113132333_new Titel', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [News] DROP CONSTRAINT [FK_News_Category_categoryId];
GO

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[News]') AND [c].[name] = N'categoryId');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [News] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [News] ALTER COLUMN [categoryId] int NULL;
GO

ALTER TABLE [News] ADD CONSTRAINT [FK_News_Category_categoryId] FOREIGN KEY ([categoryId]) REFERENCES [Category] ([Id]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241113172334_category optal ', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [News] ADD [DisplayOnHomePage] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241117101644_display on home flage ', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241118120252_cards and graph and sections ', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [Sections] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(max) NOT NULL,
    [StaticIdentifier] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [LastModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_Sections] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Graphs] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(max) NOT NULL,
    [ChartType] nvarchar(max) NOT NULL,
    [SectionId] int NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [LastModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_Graphs] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Graphs_Sections_SectionId] FOREIGN KEY ([SectionId]) REFERENCES [Sections] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [MetricCards] (
    [Id] int NOT NULL IDENTITY,
    [MainTitle] nvarchar(max) NOT NULL,
    [Value] float NOT NULL,
    [Subtitle] nvarchar(max) NOT NULL,
    [SectionId] int NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [LastModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_MetricCards] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_MetricCards_Sections_SectionId] FOREIGN KEY ([SectionId]) REFERENCES [Sections] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [GraphDataPoint] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Value] nvarchar(max) NOT NULL,
    [GraphId] int NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [LastModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_GraphDataPoint] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_GraphDataPoint_Graphs_GraphId] FOREIGN KEY ([GraphId]) REFERENCES [Graphs] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_GraphDataPoint_GraphId] ON [GraphDataPoint] ([GraphId]);
GO

CREATE INDEX [IX_Graphs_SectionId] ON [Graphs] ([SectionId]);
GO

CREATE INDEX [IX_MetricCards_SectionId] ON [MetricCards] ([SectionId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241118120905_cardAndGraph', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Graphs] ADD [XCategory] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241119123457_XCategory ', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [GraphSet] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Data] nvarchar(max) NOT NULL,
    [GraphId] int NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [LastModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_GraphSet] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_GraphSet_Graphs_GraphId] FOREIGN KEY ([GraphId]) REFERENCES [Graphs] ([Id])
);
GO

CREATE INDEX [IX_GraphSet_GraphId] ON [GraphSet] ([GraphId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241119124046_GraphSets', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [Minerals] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [MineralsImage] nvarchar(max) NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [LastModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_Minerals] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [MineralsIndustries] (
    [Id] int NOT NULL IDENTITY,
    [Titel] nvarchar(max) NOT NULL,
    [IndustryImage] nvarchar(max) NOT NULL,
    [MineralId] int NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [LastModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_MineralsIndustries] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_MineralsIndustries_Minerals_MineralId] FOREIGN KEY ([MineralId]) REFERENCES [Minerals] ([Id])
);
GO

CREATE TABLE [MineralsProprty] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [MineralId] int NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [LastModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_MineralsProprty] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_MineralsProprty_Minerals_MineralId] FOREIGN KEY ([MineralId]) REFERENCES [Minerals] ([Id])
);
GO

CREATE INDEX [IX_MineralsIndustries_MineralId] ON [MineralsIndustries] ([MineralId]);
GO

CREATE INDEX [IX_MineralsProprty_MineralId] ON [MineralsProprty] ([MineralId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241120085117_MinelAdded', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Graphs] ADD [StudyId] int NULL;
GO

CREATE TABLE [StudyCategories] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Image] nvarchar(max) NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [LastModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_StudyCategories] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Study] (
    [Id] int NOT NULL IDENTITY,
    [TitLe] nvarchar(max) NOT NULL,
    [StudyName] nvarchar(max) NOT NULL,
    [Body] nvarchar(max) NOT NULL,
    [PublishDate] datetime2 NOT NULL,
    [IsActive] bit NOT NULL,
    [IsApproved] bit NOT NULL,
    [References] nvarchar(max) NOT NULL,
    [CategoryId] int NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [LastModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_Study] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Study_StudyCategories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [StudyCategories] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_Graphs_StudyId] ON [Graphs] ([StudyId]);
GO

CREATE INDEX [IX_Study_CategoryId] ON [Study] ([CategoryId]);
GO

ALTER TABLE [Graphs] ADD CONSTRAINT [FK_Graphs_Study_StudyId] FOREIGN KEY ([StudyId]) REFERENCES [Study] ([Id]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241120200647_studyAdded', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

EXEC sp_rename N'[MineralsIndustries].[Titel]', N'Title', N'COLUMN';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241121081129_titleRename', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [StudyCategories] ADD [IsApproved] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

ALTER TABLE [Sections] ADD [IsApproved] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

ALTER TABLE [News] ADD [IsApproved] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

ALTER TABLE [MineralsProprty] ADD [IsApproved] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

ALTER TABLE [MineralsIndustries] ADD [IsApproved] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

ALTER TABLE [Minerals] ADD [IsApproved] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

ALTER TABLE [MetricCards] ADD [IsApproved] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

ALTER TABLE [GraphSet] ADD [IsApproved] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

ALTER TABLE [Graphs] ADD [IsApproved] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

ALTER TABLE [GraphDataPoint] ADD [IsApproved] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

ALTER TABLE [Category] ADD [IsApproved] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241121083523_isApproved ', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var1 sysname;
SELECT @var1 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Study]') AND [c].[name] = N'References');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Study] DROP CONSTRAINT [' + @var1 + '];');
ALTER TABLE [Study] DROP COLUMN [References];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241122080111_remove references', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var2 sysname;
SELECT @var2 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Study]') AND [c].[name] = N'TitLe');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [Study] DROP CONSTRAINT [' + @var2 + '];');
ALTER TABLE [Study] DROP COLUMN [TitLe];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241122081131_removeTitel from study ', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Study] ADD [ImagePath] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241122095618_Add image to study ', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [PageHeader] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(max) NOT NULL,
    [Content] nvarchar(max) NOT NULL,
    [PageIdentifier] nvarchar(max) NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [LastModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [IsApproved] bit NOT NULL,
    CONSTRAINT [PK_PageHeader] PRIMARY KEY ([Id])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241123113113_pageHeaderAdded', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [Companies] (
    [Id] int NOT NULL IDENTITY,
    [CompanyName] nvarchar(max) NOT NULL,
    [CompanyDescription] nvarchar(max) NOT NULL,
    [NoProject] nvarchar(max) NOT NULL,
    [NoProduct] nvarchar(max) NOT NULL,
    [Views] nvarchar(max) NOT NULL,
    [ProfileImage] nvarchar(max) NOT NULL,
    [ProjectProducDescription] nvarchar(max) NOT NULL,
    [CompanyProjects] nvarchar(max) NOT NULL,
    [CompanyId] nvarchar(450) NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [LastModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [IsApproved] bit NOT NULL,
    CONSTRAINT [PK_Companies] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Companies_AspNetUsers_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [AspNetUsers] ([Id])
);
GO

CREATE TABLE [CompanyProduct] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(max) NOT NULL,
    [ProjectImage] nvarchar(max) NOT NULL,
    [CompanyProfileId] int NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [LastModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [IsApproved] bit NOT NULL,
    CONSTRAINT [PK_CompanyProduct] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CompanyProduct_Companies_CompanyProfileId] FOREIGN KEY ([CompanyProfileId]) REFERENCES [Companies] ([Id])
);
GO

CREATE INDEX [IX_Companies_CompanyId] ON [Companies] ([CompanyId]);
GO

CREATE INDEX [IX_CompanyProduct_CompanyProfileId] ON [CompanyProduct] ([CompanyProfileId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241124073425_CompanyProfileAdded ', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var3 sysname;
SELECT @var3 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Companies]') AND [c].[name] = N'Views');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [Companies] DROP CONSTRAINT [' + @var3 + '];');
ALTER TABLE [Companies] ALTER COLUMN [Views] nvarchar(max) NULL;
GO

DECLARE @var4 sysname;
SELECT @var4 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Companies]') AND [c].[name] = N'ProjectProducDescription');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [Companies] DROP CONSTRAINT [' + @var4 + '];');
ALTER TABLE [Companies] ALTER COLUMN [ProjectProducDescription] nvarchar(max) NULL;
GO

DECLARE @var5 sysname;
SELECT @var5 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Companies]') AND [c].[name] = N'ProfileImage');
IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [Companies] DROP CONSTRAINT [' + @var5 + '];');
ALTER TABLE [Companies] ALTER COLUMN [ProfileImage] nvarchar(max) NULL;
GO

DECLARE @var6 sysname;
SELECT @var6 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Companies]') AND [c].[name] = N'NoProject');
IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [Companies] DROP CONSTRAINT [' + @var6 + '];');
ALTER TABLE [Companies] ALTER COLUMN [NoProject] nvarchar(max) NULL;
GO

DECLARE @var7 sysname;
SELECT @var7 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Companies]') AND [c].[name] = N'NoProduct');
IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [Companies] DROP CONSTRAINT [' + @var7 + '];');
ALTER TABLE [Companies] ALTER COLUMN [NoProduct] nvarchar(max) NULL;
GO

DECLARE @var8 sysname;
SELECT @var8 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Companies]') AND [c].[name] = N'CompanyProjects');
IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [Companies] DROP CONSTRAINT [' + @var8 + '];');
ALTER TABLE [Companies] ALTER COLUMN [CompanyProjects] nvarchar(max) NULL;
GO

DECLARE @var9 sysname;
SELECT @var9 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Companies]') AND [c].[name] = N'CompanyDescription');
IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [Companies] DROP CONSTRAINT [' + @var9 + '];');
ALTER TABLE [Companies] ALTER COLUMN [CompanyDescription] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241124103642_nullable company profil', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Companies] DROP CONSTRAINT [FK_Companies_AspNetUsers_CompanyId];
GO

DROP INDEX [IX_Companies_CompanyId] ON [Companies];
DECLARE @var10 sysname;
SELECT @var10 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Companies]') AND [c].[name] = N'CompanyId');
IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [Companies] DROP CONSTRAINT [' + @var10 + '];');
UPDATE [Companies] SET [CompanyId] = N'' WHERE [CompanyId] IS NULL;
ALTER TABLE [Companies] ALTER COLUMN [CompanyId] nvarchar(450) NOT NULL;
ALTER TABLE [Companies] ADD DEFAULT N'' FOR [CompanyId];
CREATE INDEX [IX_Companies_CompanyId] ON [Companies] ([CompanyId]);
GO

CREATE TABLE [SectionNumber] (
    [Id] int NOT NULL IDENTITY,
    [Number] int NOT NULL,
    [Title] nvarchar(max) NOT NULL,
    [Icon] nvarchar(max) NOT NULL,
    [SectionId] int NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [LastModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [IsApproved] bit NOT NULL,
    CONSTRAINT [PK_SectionNumber] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SectionNumber_Sections_SectionId] FOREIGN KEY ([SectionId]) REFERENCES [Sections] ([Id])
);
GO

CREATE INDEX [IX_SectionNumber_SectionId] ON [SectionNumber] ([SectionId]);
GO

ALTER TABLE [Companies] ADD CONSTRAINT [FK_Companies_AspNetUsers_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241125203102_numberSectionAdded', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [AspNetUsers] ADD [DateJoined] datetime2 NULL;
GO

ALTER TABLE [AspNetUsers] ADD [IsBanned] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241126115545_IsBannedFlagAdded ', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Graphs] ADD [GrapRawData] nvarchar(max) NOT NULL DEFAULT N'';
GO

CREATE TABLE [InvestmentOpportunities] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(max) NOT NULL,
    [TotalImports] nvarchar(max) NOT NULL,
    [TotalExports] nvarchar(max) NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [LastModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [IsApproved] bit NOT NULL,
    CONSTRAINT [PK_InvestmentOpportunities] PRIMARY KEY ([Id])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241129051943_grapRawData', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241129052901_updateGraphjson ', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [InvestmentOpportunities] ADD [Image] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241129125332_addImageToInvesmentOpportuntity', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Graphs] ADD [GrapTitleConfig] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241203195735_TitelConfig', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var11 sysname;
SELECT @var11 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Graphs]') AND [c].[name] = N'GrapTitleConfig');
IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [Graphs] DROP CONSTRAINT [' + @var11 + '];');
ALTER TABLE [Graphs] ALTER COLUMN [GrapTitleConfig] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241203202554_nullable titleconfig', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [InvestmentOpportunities] ADD [body] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241204122441_addInvestmentBody', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [InvestmentOpportunities] ADD [ImageCoverPath] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241205061206_addCoverimageTopportiunty', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [News] ADD [CoverImagePath] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241205075615_AddCoverToNews', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var12 sysname;
SELECT @var12 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Companies]') AND [c].[name] = N'Views');
IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [Companies] DROP CONSTRAINT [' + @var12 + '];');
ALTER TABLE [Companies] ALTER COLUMN [Views] int NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241214111227_viewsToIint', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var13 sysname;
SELECT @var13 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Companies]') AND [c].[name] = N'Views');
IF @var13 IS NOT NULL EXEC(N'ALTER TABLE [Companies] DROP CONSTRAINT [' + @var13 + '];');
UPDATE [Companies] SET [Views] = 0 WHERE [Views] IS NULL;
ALTER TABLE [Companies] ALTER COLUMN [Views] int NOT NULL;
ALTER TABLE [Companies] ADD DEFAULT 0 FOR [Views];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241214113244_upadtviwas not null', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [Recommendations] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [LastModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [IsApproved] bit NOT NULL,
    CONSTRAINT [PK_Recommendations] PRIMARY KEY ([Id])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241214190759_recommendationAdedd', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Recommendations] ADD [IsRead] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241214192928_addIsread', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var14 sysname;
SELECT @var14 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Companies]') AND [c].[name] = N'Views');
IF @var14 IS NOT NULL EXEC(N'ALTER TABLE [Companies] DROP CONSTRAINT [' + @var14 + '];');
ALTER TABLE [Companies] ALTER COLUMN [Views] int NULL;
GO

ALTER TABLE [Companies] ADD [Latitude] float NOT NULL DEFAULT 0.0E0;
GO

ALTER TABLE [Companies] ADD [Longitude] float NOT NULL DEFAULT 0.0E0;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241216165626_longLat', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [MineralsProprty] ADD [DescriptionEn] nvarchar(max) NULL;
GO

ALTER TABLE [MineralsProprty] ADD [TitleEn] nvarchar(max) NULL;
GO

ALTER TABLE [MineralsIndustries] ADD [TitleEn] nvarchar(max) NULL;
GO

ALTER TABLE [Minerals] ADD [DescriptionEn] nvarchar(max) NULL;
GO

ALTER TABLE [Minerals] ADD [NameEn] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241219163844_enToMineral', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Sections] ADD [DescriptionEn] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [Sections] ADD [TitleEn] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [SectionNumber] ADD [TitleEn] nvarchar(max) NULL;
GO

ALTER TABLE [MetricCards] ADD [MainTitleEn] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [MetricCards] ADD [SubtitleEn] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [Graphs] ADD [TitleEn] nvarchar(max) NULL;
GO

ALTER TABLE [GraphDataPoint] ADD [NameEn] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241221130604_AddEnTOSection', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var15 sysname;
SELECT @var15 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Sections]') AND [c].[name] = N'TitleEn');
IF @var15 IS NOT NULL EXEC(N'ALTER TABLE [Sections] DROP CONSTRAINT [' + @var15 + '];');
ALTER TABLE [Sections] ALTER COLUMN [TitleEn] nvarchar(max) NULL;
GO

DECLARE @var16 sysname;
SELECT @var16 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Sections]') AND [c].[name] = N'DescriptionEn');
IF @var16 IS NOT NULL EXEC(N'ALTER TABLE [Sections] DROP CONSTRAINT [' + @var16 + '];');
ALTER TABLE [Sections] ALTER COLUMN [DescriptionEn] nvarchar(max) NULL;
GO

DECLARE @var17 sysname;
SELECT @var17 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Minerals]') AND [c].[name] = N'NameEn');
IF @var17 IS NOT NULL EXEC(N'ALTER TABLE [Minerals] DROP CONSTRAINT [' + @var17 + '];');
ALTER TABLE [Minerals] ALTER COLUMN [NameEn] nvarchar(max) NULL;
GO

DECLARE @var18 sysname;
SELECT @var18 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[MetricCards]') AND [c].[name] = N'MainTitleEn');
IF @var18 IS NOT NULL EXEC(N'ALTER TABLE [MetricCards] DROP CONSTRAINT [' + @var18 + '];');
ALTER TABLE [MetricCards] ALTER COLUMN [MainTitleEn] nvarchar(max) NULL;
GO

ALTER TABLE [GraphSet] ADD [NameEn] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241221173922_ensicover ', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [PageHeader] ADD [ContentEn] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [PageHeader] ADD [TitleEn] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241222141431_pageHeaderLocale', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Study] ADD [BodyEn] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [Study] ADD [StudyNameEn] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241223080901_localToStudy ', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [CompanyProduct] ADD [TitleEn] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [Companies] ADD [CompanyDescriptionEn] nvarchar(max) NULL;
GO

ALTER TABLE [Companies] ADD [CompanyNameEn] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [Companies] ADD [ProjectProducDescriptionEn] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241223141021_addLocalTocompanyProfile ', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [InvestmentOpportunities] ADD [TitleEn] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [InvestmentOpportunities] ADD [bodyEn] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241224052156_AddLocalToInvestmentOpportunity', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [News] ADD [ContentEn] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [News] ADD [SummaryEn] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [News] ADD [TitleEn] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241225061333_enToNews', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [StudyCategories] ADD [DescriptionEn] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [StudyCategories] ADD [NameEn] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250101110017_localToStudyCategory ', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var19 sysname;
SELECT @var19 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Companies]') AND [c].[name] = N'CompanyNameEn');
IF @var19 IS NOT NULL EXEC(N'ALTER TABLE [Companies] DROP CONSTRAINT [' + @var19 + '];');
ALTER TABLE [Companies] DROP COLUMN [CompanyNameEn];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250120105938_Addcompanyname', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [MiningAreaMap] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(max) NOT NULL,
    [ImageUrl] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [LastModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [IsApproved] bit NOT NULL,
    CONSTRAINT [PK_MiningAreaMap] PRIMARY KEY ([Id])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250428090140_MapAreaMapping', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var20 sysname;
SELECT @var20 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[MiningAreaMap]') AND [c].[name] = N'Description');
IF @var20 IS NOT NULL EXEC(N'ALTER TABLE [MiningAreaMap] DROP CONSTRAINT [' + @var20 + '];');
UPDATE [MiningAreaMap] SET [Description] = N'' WHERE [Description] IS NULL;
ALTER TABLE [MiningAreaMap] ALTER COLUMN [Description] nvarchar(max) NOT NULL;
ALTER TABLE [MiningAreaMap] ADD DEFAULT N'' FOR [Description];
GO

ALTER TABLE [MiningAreaMap] ADD [DescriptionEn] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [MiningAreaMap] ADD [TitleEn] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250428102939_addlocalcolumnToMaps', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [MiningAreaMap] ADD [SubTitle] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [MiningAreaMap] ADD [SubTitleEn] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250428125411_SubtiteleAddToMap', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [InvestmentOpportunities] ADD [SubTitle] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [InvestmentOpportunities] ADD [SubTitleEn] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250428141216_subtitletoInvestmenopportiunity', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

EXEC sp_rename N'[InvestmentOpportunities].[SubTitleEn]', N'ExtraDetailsEn', N'COLUMN';
GO

EXEC sp_rename N'[InvestmentOpportunities].[SubTitle]', N'ExtraDetails', N'COLUMN';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250428150438_AddExtraDetailToooInvestmentOpportunity', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [SectionNumber] ADD [StatisticsSummary] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250428164136_iconSummartytostring ', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Graphs] ADD [LegendConfig] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250429115030_LegendConfigAdded', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var21 sysname;
SELECT @var21 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Companies]') AND [c].[name] = N'Longitude');
IF @var21 IS NOT NULL EXEC(N'ALTER TABLE [Companies] DROP CONSTRAINT [' + @var21 + '];');
ALTER TABLE [Companies] ALTER COLUMN [Longitude] float NULL;
GO

DECLARE @var22 sysname;
SELECT @var22 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Companies]') AND [c].[name] = N'Latitude');
IF @var22 IS NOT NULL EXEC(N'ALTER TABLE [Companies] DROP CONSTRAINT [' + @var22 + '];');
ALTER TABLE [Companies] ALTER COLUMN [Latitude] float NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250429171953_nlllforlattandLang', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [StudyAttachment] (
    [Id] int NOT NULL IDENTITY,
    [FileName] nvarchar(max) NOT NULL,
    [FilePath] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [StudyId] int NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [LastModifiedDate] datetime2 NULL,
    [IsDeleted] bit NOT NULL,
    [IsApproved] bit NOT NULL,
    CONSTRAINT [PK_StudyAttachment] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_StudyAttachment_Study_StudyId] FOREIGN KEY ([StudyId]) REFERENCES [Study] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_StudyAttachment_StudyId] ON [StudyAttachment] ([StudyId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250429235456_StudyAttatchmentAdded', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [Notification] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(max) NOT NULL,
    [Message] nvarchar(max) NOT NULL,
    [SenderUserId] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [ActionUrl] nvarchar(max) NULL,
    [Type] nvarchar(max) NULL,
    CONSTRAINT [PK_Notification] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [UserNotification] (
    [NotificationId] int NOT NULL,
    [UserId] nvarchar(450) NOT NULL,
    [IsRead] bit NOT NULL,
    CONSTRAINT [PK_UserNotification] PRIMARY KEY ([NotificationId], [UserId]),
    CONSTRAINT [FK_UserNotification_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_UserNotification_Notification_NotificationId] FOREIGN KEY ([NotificationId]) REFERENCES [Notification] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_UserNotification_UserId] ON [UserNotification] ([UserId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250507063645_NotificaionAdded', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250507084644_NotificationTableNamesModified ', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [AspNetUsers] ADD [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250507223426_isdeletedAddedToUser', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [AspNetUsers] ADD [LastLoginDate] datetime2 NULL;
GO

ALTER TABLE [AspNetUsers] ADD [LoginCount] int NOT NULL DEFAULT 0;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250508022730_AddAccountstats', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [AspNetUsers] ADD [ProfileImageUrl] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250508042022_ImageUrlToUser', N'8.0.11');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Study] ADD [CoverImagePath] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250511195339_coverimageInthe studies', N'8.0.11');
GO

COMMIT;
GO

