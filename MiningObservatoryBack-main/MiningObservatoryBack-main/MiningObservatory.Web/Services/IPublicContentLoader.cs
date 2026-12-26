using MiningObservatory.Web.ViewModels.Public;

namespace MiningObservatory.Web.Services;

public interface IPublicContentLoader
{
    Task<PageHeaderViewModel?> LoadPageHeaderAsync(string pageId, CancellationToken cancellationToken = default);
    Task<SectionMetricsViewModel?> LoadSectionMetricsAsync(string staticId, CancellationToken cancellationToken = default);
    /// <summary>Home preview panels — metric cards only (no chart graph payload).</summary>
    Task<SectionMetricsViewModel?> LoadSectionMetricsCardsOnlyAsync(string staticId, CancellationToken cancellationToken = default);
    Task<NumbersSectionViewModel?> LoadNumbersSectionAsync(string staticId, CancellationToken cancellationToken = default);
    Task<LatestNewsSectionViewModel> LoadLatestNewsAsync(string apiBaseUrl, bool isRtl, CancellationToken cancellationToken = default);
    Task<MaterialsCarouselViewModel> LoadMineralsCarouselAsync(string apiBaseUrl, int pageNumber, int pageSize, bool isRtl, CancellationToken cancellationToken = default);

    Task<StudyListViewModel> LoadStudyListAsync(string apiBaseUrl, int page, int size, bool isRtl, CancellationToken cancellationToken = default);
    Task<StudyDetailsViewModel?> LoadStudyDetailsAsync(string apiBaseUrl, int id, bool isRtl, CancellationToken cancellationToken = default);

    Task<BusinessIndexViewModel> LoadBusinessIndexAsync(string apiBaseUrl, int page, int size, bool isRtl, CancellationToken cancellationToken = default);
    Task<PagedListViewModel<CompanyCardViewModel>> LoadApprovedCompaniesAsync(string apiBaseUrl, int page, int size, CancellationToken cancellationToken = default);
    Task<CompanyProfilePageViewModel?> LoadCompanyProfileAsync(string apiBaseUrl, string companyUserId, bool isRtl, CancellationToken cancellationToken = default);

    Task<InvestmentListViewModel> LoadInvestmentListAsync(string apiBaseUrl, int page, int size, bool isRtl, CancellationToken cancellationToken = default);
    Task<InvestmentDetailsViewModel?> LoadInvestmentDetailsAsync(string apiBaseUrl, int id, bool isRtl, CancellationToken cancellationToken = default);

    Task<NewsDetailsViewModel?> LoadNewsDetailsAsync(string apiBaseUrl, int id, CancellationToken cancellationToken = default);

    Task<MaterialListViewModel> LoadMaterialListAsync(string apiBaseUrl, int page, int size, bool isRtl, CancellationToken cancellationToken = default);
    Task<MaterialDetailsViewModel?> LoadMaterialDetailsAsync(string apiBaseUrl, int id, CancellationToken cancellationToken = default);

    Task<MiningMapsSectionViewModel> LoadMiningMapsAsync(string apiBaseUrl, bool isRtl, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FacilityMapMarkerViewModel>> LoadFacilityMapMarkersAsync(string apiBaseUrl, bool isRtl = true, CancellationToken cancellationToken = default);
    Task<AboutObservatoryViewModel> LoadAboutObservatoryAsync(string apiBaseUrl, bool isRtl, CancellationToken cancellationToken = default);

    SearchScaffoldViewModel BuildSearchScaffold(bool isRtl, IConfiguration configuration);
}
