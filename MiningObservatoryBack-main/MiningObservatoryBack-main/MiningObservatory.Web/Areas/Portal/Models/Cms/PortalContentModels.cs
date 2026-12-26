using Microsoft.AspNetCore.Components.Forms;
using MiningObservatory.DAL.Entities;

namespace MiningObservatory.Web.Areas.Portal.Models.Cms;

public sealed class PortalMineralEditModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DescriptionEn { get; set; } = string.Empty;
    public string? MineralsImagePath { get; set; }
    public IBrowserFile? MineralsImage { get; set; }
    public string GeologicalDescriptionAr { get; set; } = string.Empty;
    public string GeologicalDescriptionEn { get; set; } = string.Empty;
    public string LocationDescriptionAr { get; set; } = string.Empty;
    public string LocationDescriptionEn { get; set; } = string.Empty;
    public string MapReference { get; set; } = string.Empty;
    public string ReferenceSource { get; set; } = string.Empty;
    public string VerifiedBy { get; set; } = string.Empty;
    public DateTime? LastReviewed { get; set; }
    public bool Approved { get; set; } = true;
    public bool Visible { get; set; } = true;
    public string Status { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public List<PortalMineralPropertyModel> Properties { get; set; } = [];
    public List<PortalMineralIndustryModel> Industries { get; set; } = [];
    public List<PortalMineralLocationModel> Locations { get; set; } = [];
    public List<PortalMineralOreGradeModel> OreGrades { get; set; } = [];
}

public sealed class PortalMineralPropertyModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string TitleEn { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DescriptionEn { get; set; } = string.Empty;
}

public sealed class PortalMineralIndustryModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string TitleEn { get; set; } = string.Empty;
    public string? IndustryImagePath { get; set; }
    public IBrowserFile? IndustryImage { get; set; }
}

public sealed class PortalMineralLocationModel
{
    public int Id { get; set; }
    public string LocationDescriptionAr { get; set; } = string.Empty;
    public string LocationDescriptionEn { get; set; } = string.Empty;
    public string GisReference { get; set; } = string.Empty;
    public string MapLayer { get; set; } = string.Empty;
    public string Governorate { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string GeoJson { get; set; } = string.Empty;
    public string ReferenceSource { get; set; } = string.Empty;
    public string VerifiedBy { get; set; } = string.Empty;
    public DateTime? LastReviewed { get; set; }
    public bool Approved { get; set; }
    public bool Visible { get; set; } = true;
    public int DisplayOrder { get; set; }
}

public sealed class PortalMineralOreGradeModel
{
    public int Id { get; set; }
    public string OreGrade { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public DateTime? VerifiedDate { get; set; }
    public bool Approved { get; set; }
    public bool Visible { get; set; } = true;
    public int DisplayOrder { get; set; }
}

public sealed class PortalCategoryEditModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DescriptionEn { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
    public IBrowserFile? Image { get; set; }
}

public sealed class PortalStudyEditModel
{
    public int Id { get; set; }
    public string StudyName { get; set; } = string.Empty;
    public string StudyNameEn { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string BodyEn { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public DateTime PublishDate { get; set; } = DateTime.Today;
    public bool IsActive { get; set; }
    public string? ImagePath { get; set; }
    public string? CoverImagePath { get; set; }
    public IBrowserFile? Image { get; set; }
    public IBrowserFile? CoverImage { get; set; }
    public List<PortalExistingAttachmentModel> ExistingAttachments { get; set; } = [];
    public List<PortalNewAttachmentModel> NewAttachments { get; set; } = [];
    public List<int> DeletedAttachmentIds { get; set; } = [];
}

public sealed class PortalExistingAttachmentModel
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long? FileSizeBytes { get; set; }
    public StudyAttachmentPublicationStatus PublicationStatus { get; set; }
    public bool Visible { get; set; } = true;
    public bool RequiresPdfConversion { get; set; }
    public string PublishedPdfPath { get; set; } = string.Empty;
}

public sealed class PortalNewAttachmentModel
{
    public Guid ClientKey { get; } = Guid.NewGuid();
    public IBrowserFile? File { get; set; }
    public string Description { get; set; } = string.Empty;
    public StudyAttachmentPublicationStatus PublicationStatus { get; set; } = StudyAttachmentPublicationStatus.Draft;
    public bool Visible { get; set; } = true;
    /// <summary>Client-side validation message; not persisted.</summary>
    public string? UploadError { get; set; }
}

public sealed class PortalNewsEditModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string TitleEn { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string SummaryEn { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string ContentEn { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public DateTime PublishedDate { get; set; } = DateTime.Today;
    public string? ImageUrl { get; set; }
    public string? CoverImagePath { get; set; }
    public IBrowserFile? Image { get; set; }
    public IBrowserFile? CoverImage { get; set; }
    public bool IsPublished { get; set; }
}

public sealed class PortalCompanyEditModel
{
    public int Id { get; set; }
    public string CompanyId { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string CompanyNameEn { get; set; } = string.Empty;
    public string CompanyDescription { get; set; } = string.Empty;
    public string CompanyDescriptionEn { get; set; } = string.Empty;
    public string NoProject { get; set; } = string.Empty;
    public string NoProduct { get; set; } = string.Empty;
    public string ProjectProducDescription { get; set; } = string.Empty;
    public string ProjectProducDescriptionEn { get; set; } = string.Empty;
    public string? ProfileImage { get; set; }
    public IBrowserFile? CompanyLogo { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public int LayerType { get; set; }
    public string? WebsiteUrl { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public string? IndustryAr { get; set; }
    public string? IndustryEn { get; set; }
    public string? ActivityAr { get; set; }
    public string? ActivityEn { get; set; }
    public string? LicenseInfoAr { get; set; }
    public string? LicenseInfoEn { get; set; }
    public int DisplayOrder { get; set; }
    public List<string> ExistingProjectPaths { get; set; } = [];
    public List<IBrowserFile> NewProjectFiles { get; set; } = [];
    public List<PortalCompanyProductModel> Products { get; set; } = [];
    public bool IsApproved { get; set; }
}

public sealed class PortalCompanyProductModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string TitleEn { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
    public IBrowserFile? ProjectImage { get; set; }
}

public sealed class PortalInvestmentEditModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string TitleEn { get; set; } = string.Empty;
    public string ExtraDetails { get; set; } = string.Empty;
    public string ExtraDetailsEn { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string BodyEn { get; set; } = string.Empty;
    public string? TotalImports { get; set; }
    public string? TotalExports { get; set; }
    public string? ImagePath { get; set; }
    public string? CoverImagePath { get; set; }
    public IBrowserFile? Image { get; set; }
    public IBrowserFile? CoverImage { get; set; }
}

public sealed class PortalMapEditModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string TitleEn { get; set; } = string.Empty;
    public string SubTitle { get; set; } = string.Empty;
    public string SubTitleEn { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DescriptionEn { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public IBrowserFile? Image { get; set; }
}
