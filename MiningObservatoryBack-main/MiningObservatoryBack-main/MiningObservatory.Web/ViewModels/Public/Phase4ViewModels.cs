using System.ComponentModel.DataAnnotations;

namespace MiningObservatory.Web.ViewModels.Public;

public class DetailHeroViewModel
{
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string? ImageSrc { get; set; }
    public DateTime? PublishedDate { get; set; }
}

public class AttachmentViewModel
{
    public string FileName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DownloadUrl { get; set; } = string.Empty;
    public string? OpenUrl { get; set; }
    public string? ViewerUrl { get; set; }
    public string ContentType { get; set; } = string.Empty;
    public bool IsPdf { get; set; }
    public bool IsImage { get; set; }
    public bool RequiresPdfConversion { get; set; }
    public string StatusLabel { get; set; } = string.Empty;
}

public class StudyCardViewModel
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public DateTime PublishDate { get; set; }
    public string? ImageSrc { get; set; }
    public string? CoverImageSrc { get; set; }
    public string? CategoryName { get; set; }
    public string? CategoryImageSrc { get; set; }
}

public class StudyListViewModel
{
    public PageHeaderViewModel PageHeader { get; set; } = new();
    public PagedListViewModel<StudyCardViewModel> Studies { get; set; } = new();
    public string? SearchQuery { get; set; }
    public bool IsRtl { get; set; } = true;
}

public class StudyDetailsViewModel
{
    public DetailHeroViewModel Hero { get; set; } = new();
    public string Body { get; set; } = string.Empty;
    public string? CategoryName { get; set; }
    public string? Overview { get; set; }
    public string? Objectives { get; set; }
    public string? Methodology { get; set; }
    public string? Results { get; set; }
    public string? Recommendations { get; set; }
    public string? References { get; set; }
    public string? Authors { get; set; }
    public IReadOnlyList<AttachmentViewModel> Attachments { get; set; } = Array.Empty<AttachmentViewModel>();
    public bool IsRtl { get; set; } = true;
}

public class CompanyCardViewModel
{
    public int Id { get; set; }
    public string CompanyUserId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? NoProject { get; set; }
    public string? NoProduct { get; set; }
    public string? ImageSrc { get; set; }
    public string ProjectsLabel { get; set; } = string.Empty;
    public string ProductsLabel { get; set; } = string.Empty;
}

public class BusinessWhyInvestViewModel
{
    public string? Title { get; set; }
    public IReadOnlyList<string> Items { get; set; } = Array.Empty<string>();
    public bool HasContent => !string.IsNullOrWhiteSpace(Title) || Items.Count > 0;
}

public class BusinessIndexViewModel
{
    public PageHeaderViewModel PageHeader { get; set; } = new();
    public BusinessWhyInvestViewModel WhyInvest { get; set; } = new();
    public PagedListViewModel<CompanyCardViewModel> Companies { get; set; } = new();
    public PagedListViewModel<InvestmentCardViewModel> Investments { get; set; } = new();
    public bool IsRtl { get; set; } = true;
}

public class CompanyProfilePageViewModel
{
    public DetailHeroViewModel Hero { get; set; } = new();
    public string Description { get; set; } = string.Empty;
    public string? ProjectProductDescription { get; set; }
    public string? NoProject { get; set; }
    public string? NoProduct { get; set; }
    public int Views { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public bool HasMapCoordinates => Latitude.HasValue && Longitude.HasValue && (Latitude != 0 || Longitude != 0);
    public string? WebsiteUrl { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public string? Industry { get; set; }
    public string? Activity { get; set; }
    public string? LicenseInfo { get; set; }
    public bool HasContacts =>
        !string.IsNullOrWhiteSpace(WebsiteUrl)
        || !string.IsNullOrWhiteSpace(ContactEmail)
        || !string.IsNullOrWhiteSpace(ContactPhone);
    public bool HasOverview => !string.IsNullOrWhiteSpace(Description);
    public bool HasActivity => !string.IsNullOrWhiteSpace(Activity) || !string.IsNullOrWhiteSpace(Industry);
    public bool HasLicense => !string.IsNullOrWhiteSpace(LicenseInfo);
    public IReadOnlyList<CompanyProductViewModel> Products { get; set; } = Array.Empty<CompanyProductViewModel>();
    public IReadOnlyList<string> ProjectImages { get; set; } = Array.Empty<string>();
    public IReadOnlyList<InvestmentCardViewModel> RelatedInvestments { get; set; } = Array.Empty<InvestmentCardViewModel>();
    public IReadOnlyList<CompanyCardViewModel> RelatedCompanies { get; set; } = Array.Empty<CompanyCardViewModel>();
    public string ApiBaseUrl { get; set; } = string.Empty;
    public bool IsRtl { get; set; } = true;
}

public class CompanyProductViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? ImageSrc { get; set; }
}

public class InvestmentCardViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? ExtraDetails { get; set; }
    public string? ImageSrc { get; set; }
}

public class InvestmentListViewModel
{
    public PageHeaderViewModel? PageHeader { get; set; }
    public PagedListViewModel<InvestmentCardViewModel> Items { get; set; } = new();
    public bool IsRtl { get; set; } = true;
}

public class InvestmentDetailsViewModel
{
    public DetailHeroViewModel Hero { get; set; } = new();
    public string Body { get; set; } = string.Empty;
    public string? TotalImports { get; set; }
    public string? TotalExports { get; set; }
    public bool IsRtl { get; set; } = true;
}

public class NewsDetailsViewModel
{
    public DetailHeroViewModel Hero { get; set; } = new();
    public string Content { get; set; } = string.Empty;
    public string? Author { get; set; }
    public int ViewCount { get; set; }
    public bool IsRtl { get; set; } = true;
}

public class MaterialPropertyViewModel
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class MaterialIndustryViewModel
{
    public string Title { get; set; } = string.Empty;
    public string? ImageSrc { get; set; }
}

public class MaterialDetailsViewModel
{
    public DetailHeroViewModel Hero { get; set; } = new();
    public string Description { get; set; } = string.Empty;
    public string? GeologicalDescription { get; set; }
    public string? LocationDescription { get; set; }
    public string? MapReference { get; set; }
    public string? ReferenceSource { get; set; }
    public string? VerifiedBy { get; set; }
    public DateTime? LastReviewed { get; set; }
    public string? Status { get; set; }
    public IReadOnlyList<string> GalleryImages { get; set; } = Array.Empty<string>();
    public IReadOnlyList<MaterialPropertyViewModel> Properties { get; set; } = Array.Empty<MaterialPropertyViewModel>();
    public IReadOnlyList<MaterialIndustryViewModel> Industries { get; set; } = Array.Empty<MaterialIndustryViewModel>();
    public IReadOnlyList<MaterialLocationViewModel> Locations { get; set; } = Array.Empty<MaterialLocationViewModel>();
    public IReadOnlyList<MaterialOreGradeViewModel> OreGrades { get; set; } = Array.Empty<MaterialOreGradeViewModel>();
    public bool IsRtl { get; set; } = true;
}

public class MaterialLocationViewModel
{
    public string? LocationDescription { get; set; }
    public string? Governorate { get; set; }
    public string? Region { get; set; }
    public string? GisReference { get; set; }
    public string? MapLayer { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string? ReferenceSource { get; set; }
}

public class MaterialOreGradeViewModel
{
    public string OreGrade { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public string? Source { get; set; }
    public DateTime? VerifiedDate { get; set; }
}

public class MaterialListViewModel
{
    public PageHeaderViewModel? PageHeader { get; set; }
    public PagedListViewModel<MaterialCardViewModel> Items { get; set; } = new();
    public string? SearchQuery { get; set; }
    public bool IsRtl { get; set; } = true;
}

public class MiningMapItemViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string SubTitle { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImageSrc { get; set; } = string.Empty;
}

public class MiningMapsSectionViewModel
{
    public string SectionTitle { get; set; } = string.Empty;
    public IReadOnlyList<MiningMapItemViewModel> Items { get; set; } = Array.Empty<MiningMapItemViewModel>();
    public bool HasItems => Items.Count > 0;
}

public sealed class AlgoliaHitViewModel
{
    public string Title { get; set; } = "";
    public string? TitleEn { get; set; }
    public string? Snippet { get; set; }
    public string Route { get; set; } = "/";
    public string? ImageUrl { get; set; }
    public string? TypeLabel { get; set; }
}

public class SearchScaffoldViewModel
{
    public bool Enabled { get; set; }
    public string? AppId { get; set; }
    public string? SearchApiKey { get; set; }
    public string? IndexName { get; set; }
    public string Placeholder { get; set; } = string.Empty;
    public string Hint { get; set; } = string.Empty;
    public string ResultsUrl { get; set; } = "/Public/Search";
}

public sealed class SearchResultsViewModel
{
    public bool IsRtl { get; set; }
    public string Query { get; set; } = "";
    public bool AlgoliaConfigured { get; set; }
    public IReadOnlyList<AlgoliaHitViewModel> Hits { get; set; } = Array.Empty<AlgoliaHitViewModel>();
}

public class RecommendationFormViewModel
{
    [Required(ErrorMessage = "العنوان مطلوب")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "الوصف مطلوب")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}
