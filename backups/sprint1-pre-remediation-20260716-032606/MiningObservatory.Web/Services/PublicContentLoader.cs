using Microsoft.AspNetCore.Http;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.DAL.Exceptions;
using MiningObservatory.DAL.Models.Section;
using MiningObservatory.Web.Infrastructure;
using MiningObservatory.Web.ViewModels.Public;

namespace MiningObservatory.Web.Services;

public class PublicContentLoader : IPublicContentLoader
{
    private readonly IStaticService _staticService;
    private readonly ISectionService _sectionService;
    private readonly INewsService _newsService;
    private readonly IMineralsService _mineralsService;
    private readonly IStudyService _studyService;
    private readonly ICompanyProfileService _companyProfileService;
    private readonly IInvestmentOpportunitiesService _investmentService;
    private readonly IMiningAreaMapService _miningAreaMapService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<PublicContentLoader> _logger;

    public PublicContentLoader(
        IStaticService staticService,
        ISectionService sectionService,
        INewsService newsService,
        IMineralsService mineralsService,
        IStudyService studyService,
        ICompanyProfileService companyProfileService,
        IInvestmentOpportunitiesService investmentService,
        IMiningAreaMapService miningAreaMapService,
        IHttpContextAccessor httpContextAccessor,
        ILogger<PublicContentLoader> logger)
    {
        _staticService = staticService;
        _sectionService = sectionService;
        _newsService = newsService;
        _mineralsService = mineralsService;
        _studyService = studyService;
        _companyProfileService = companyProfileService;
        _investmentService = investmentService;
        _miningAreaMapService = miningAreaMapService;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    private bool IsArabic => _httpContextAccessor.HttpContext?.Request.Headers["Accept-Language"].ToString() == "ar";

    public async Task<PageHeaderViewModel?> LoadPageHeaderAsync(string pageId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _staticService.GetPageHeaderUiAsync(pageId);
            if (!response.IsSuccess || response.Result is null)
                return null;

            return new PageHeaderViewModel
            {
                Title = response.Result.Title ?? string.Empty,
                Content = response.Result.Content ?? string.Empty,
                PageIdentifier = response.Result.PageIdentifier
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load page header for {PageId}", pageId);
            return null;
        }
    }

    public async Task<SectionMetricsViewModel?> LoadSectionMetricsAsync(string staticId, CancellationToken cancellationToken = default)
    {
        try
        {
            var section = await _sectionService.GetSectionDataForLanAsync(staticId);
            return MapSection(section);
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning(ex, "Section not found: {StaticId}", staticId);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load section {StaticId}", staticId);
            return null;
        }
    }

    public async Task<NumbersSectionViewModel?> LoadNumbersSectionAsync(string staticId, CancellationToken cancellationToken = default)
    {
        try
        {
            var section = await _sectionService.GetNumberSectionUI(staticId);
            return new NumbersSectionViewModel
            {
                Title = section.Title ?? string.Empty,
                Description = section.Description ?? string.Empty,
                Cards = section.SectionNumbers?.Select(c => new NumberCardViewModel
                {
                    Id = c.Id,
                    Title = c.Title ?? string.Empty,
                    StatisticsSummary = c.StatisticsSummary ?? string.Empty,
                    Icon = c.Icon
                }).ToList() ?? []
            };
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning(ex, "Number section not found: {StaticId}", staticId);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load number section {StaticId}", staticId);
            return null;
        }
    }

    public async Task<LatestNewsSectionViewModel> LoadLatestNewsAsync(string apiBaseUrl, bool isRtl, CancellationToken cancellationToken = default)
    {
        var model = new LatestNewsSectionViewModel
        {
            SectionTitle = isRtl ? "آخر أخبار التعدين في الفجيرة" : "Latest mining news in Fujairah",
            ShowMoreLabel = isRtl ? "عرض المزيد" : "Show more"
        };

        try
        {
            var news = await _newsService.GetLatestNewsAsync();
            model.Items = news.Select(n => new NewsCardViewModel
            {
                Id = n.Id,
                Title = n.Title ?? string.Empty,
                Summary = n.Summary ?? string.Empty,
                PublishedDate = n.PublishedDate,
                ImageUrl = n.ImageUrl,
                ImageSrc = PublicMediaUrls.NewsImage(apiBaseUrl, n.ImageUrl)
            }).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load latest news");
        }

        return model;
    }

    public async Task<MaterialsCarouselViewModel> LoadMineralsCarouselAsync(
        string apiBaseUrl, int pageNumber, int pageSize, bool isRtl, CancellationToken cancellationToken = default)
    {
        var model = new MaterialsCarouselViewModel
        {
            SectionTitle = isRtl ? "المواد الخام والصناعية في الفجيرة" : "Raw and industrial materials in Fujairah",
            ShowMoreLabel = isRtl ? "عرض المزيد" : "Show more",
            ShowMoreUrl = "/Public/Minerals/All"
        };

        try
        {
            var paged = await _mineralsService.GetPagedMineralsForLangAsync(pageNumber, pageSize);
            model.Items = paged.data?.Select(m => new MaterialCardViewModel
            {
                Id = m.Id,
                Name = m.Name ?? string.Empty,
                MineralsImage = m.MineralsImage,
                ImageSrc = PublicMediaUrls.MineralImage(apiBaseUrl, m.MineralsImage)
            }).ToList() ?? [];
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load minerals carousel");
        }

        return model;
    }

    public async Task<StudyListViewModel> LoadStudyListAsync(string apiBaseUrl, int page, int size, bool isRtl, CancellationToken cancellationToken = default)
    {
        var header = await LoadPageHeaderAsync(PublicStaticIds.Pages.StudiesAndResearch, cancellationToken);
        var model = new StudyListViewModel
        {
            IsRtl = isRtl,
            PageHeader = header ?? new PageHeaderViewModel()
        };

        try
        {
            var paged = await _studyService.GetApprovedStudyAsync(page, size);
            model.Studies = MapStudyPage(paged, apiBaseUrl);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load studies");
        }

        return model;
    }

    public async Task<StudyDetailsViewModel?> LoadStudyDetailsAsync(string apiBaseUrl, int id, bool isRtl, CancellationToken cancellationToken = default)
    {
        try
        {
            var study = await _studyService.ReadAsyncUIFroLang(id);
            return new StudyDetailsViewModel
            {
                IsRtl = isRtl,
                Hero = new DetailHeroViewModel
                {
                    Title = study.StudyName ?? string.Empty,
                    ImageSrc = PublicMediaUrls.StudyImage(apiBaseUrl, study.CoverImagePath ?? study.ImagePath),
                    PublishedDate = study.PublishDate
                },
                Body = study.Body ?? string.Empty,
                CategoryName = study.Category?.Name,
                Attachments = study.Attachments?.Select(a => new AttachmentViewModel
                {
                    FileName = a.FileName ?? string.Empty,
                    Description = a.Description ?? string.Empty,
                    DownloadUrl = PublicMediaUrls.AttachmentDownload(apiBaseUrl, a.FilePath)
                }).ToList() ?? []
            };
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning(ex, "Study {Id} not found", id);
            return null;
        }
    }

    public async Task<BusinessIndexViewModel> LoadBusinessIndexAsync(string apiBaseUrl, int page, int size, bool isRtl, CancellationToken cancellationToken = default)
    {
        var header = await LoadPageHeaderAsync(PublicStaticIds.Pages.BusinessSectorPageHeader, cancellationToken);
        var companies = await LoadApprovedCompaniesAsync(apiBaseUrl, page, size, cancellationToken);
        var investments = await LoadInvestmentCardsPageAsync(apiBaseUrl, page, size, cancellationToken);

        return new BusinessIndexViewModel
        {
            IsRtl = isRtl,
            PageHeader = header ?? new PageHeaderViewModel(),
            Companies = companies,
            Investments = investments
        };
    }

    public async Task<PagedListViewModel<CompanyCardViewModel>> LoadApprovedCompaniesAsync(
        string apiBaseUrl, int page, int size, CancellationToken cancellationToken = default)
    {
        try
        {
            var paged = await _companyProfileService.GetPagedApprovedCompanyProfileAsync(page, size);
            return new PagedListViewModel<CompanyCardViewModel>
            {
                Page = paged.Page,
                PageSize = paged.PageSize,
                TotalPages = paged.TotalPages,
                TotalRecords = paged.TotalRecords,
                Items = paged.data?.Select(c => new CompanyCardViewModel
                {
                    Id = c.Id,
                    CompanyUserId = c.CompanyId ?? string.Empty,
                    Name = c.CompanyName ?? string.Empty,
                    NoProject = c.NoProject,
                    NoProduct = c.NoProduct,
                    ImageSrc = PublicMediaUrls.CompanyImage(apiBaseUrl, c.ProfileImage)
                }).ToList() ?? []
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load companies");
            return new PagedListViewModel<CompanyCardViewModel>();
        }
    }

    public async Task<CompanyProfilePageViewModel?> LoadCompanyProfileAsync(
        string apiBaseUrl, string companyUserId, bool isRtl, CancellationToken cancellationToken = default)
    {
        try
        {
            var profile = await _companyProfileService.GetCompanyProfileByCompanyIdAsyncUI(companyUserId);
            return new CompanyProfilePageViewModel
            {
                IsRtl = isRtl,
                ApiBaseUrl = apiBaseUrl,
                Hero = new DetailHeroViewModel
                {
                    Title = profile.CompanyName ?? (isRtl ? "ملف الشركة" : "Company profile"),
                    ImageSrc = PublicMediaUrls.CompanyImage(apiBaseUrl, profile.ProfileImage)
                },
                Description = profile.CompanyDescription ?? string.Empty,
                ProjectProductDescription = profile.ProjectProducDescription,
                NoProject = profile.NoProject,
                NoProduct = profile.NoProduct,
                Views = profile.Views,
                Latitude = profile.Latitude,
                Longitude = profile.Longitude,
                Products = profile.Products?.Select(p => new CompanyProductViewModel
                {
                    Id = p.Id,
                    Title = p.Title ?? string.Empty,
                    ImageSrc = PublicMediaUrls.CompanyImage(apiBaseUrl, p.ProjectImage)
                }).ToList() ?? [],
                ProjectImages = profile.CompanyProjects?
                    .Select(img => PublicMediaUrls.CompanyImage(apiBaseUrl, img))
                    .Where(u => !string.IsNullOrEmpty(u))
                    .ToList() ?? []
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load company profile {CompanyUserId}", companyUserId);
            return null;
        }
    }

    public async Task<InvestmentListViewModel> LoadInvestmentListAsync(
        string apiBaseUrl, int page, int size, bool isRtl, CancellationToken cancellationToken = default)
    {
        return new InvestmentListViewModel
        {
            IsRtl = isRtl,
            Items = await LoadInvestmentCardsPageAsync(apiBaseUrl, page, size, cancellationToken)
        };
    }

    public async Task<InvestmentDetailsViewModel?> LoadInvestmentDetailsAsync(
        string apiBaseUrl, int id, bool isRtl, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _investmentService.GetById(id);
            if (entity is null)
                return null;

            var ar = IsArabic;
            return new InvestmentDetailsViewModel
            {
                IsRtl = isRtl,
                Hero = new DetailHeroViewModel
                {
                    Title = ar ? entity.Title : entity.TitleEn,
                    ImageSrc = PublicMediaUrls.InvestmentImage(apiBaseUrl, entity.ImageCoverPath ?? entity.Image)
                },
                Body = ar ? entity.body : entity.bodyEn,
                TotalImports = entity.TotalImports,
                TotalExports = entity.TotalExports
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Investment {Id} not found", id);
            return null;
        }
    }

    public async Task<NewsDetailsViewModel?> LoadNewsDetailsAsync(string apiBaseUrl, int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var news = await _newsService.GetByIdForLang(id);
            return new NewsDetailsViewModel
            {
                Hero = new DetailHeroViewModel
                {
                    Title = news.Title ?? string.Empty,
                    ImageSrc = PublicMediaUrls.NewsImage(apiBaseUrl, news.CoverImagePath ?? news.ImageUrl),
                    PublishedDate = news.PublishedDate
                },
                Content = news.Content ?? string.Empty,
                Author = news.Author,
                ViewCount = news.ViewCount
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "News {Id} not found", id);
            return null;
        }
    }

    public async Task<MaterialListViewModel> LoadMaterialListAsync(
        string apiBaseUrl, int page, int size, bool isRtl, CancellationToken cancellationToken = default)
    {
        var model = new MaterialListViewModel { IsRtl = isRtl };
        try
        {
            var paged = await _mineralsService.GetPagedMineralsForLangAsync(page, size);
            model.Items = new PagedListViewModel<MaterialCardViewModel>
            {
                Page = paged.Page,
                PageSize = paged.PageSize,
                TotalPages = paged.TotalPages,
                TotalRecords = paged.TotalRecords,
                Items = paged.data?.Select(m => new MaterialCardViewModel
                {
                    Id = m.Id,
                    Name = m.Name ?? string.Empty,
                    ImageSrc = PublicMediaUrls.MineralImage(apiBaseUrl, m.MineralsImage)
                }).ToList() ?? []
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load materials list");
        }

        return model;
    }

    public async Task<MaterialDetailsViewModel?> LoadMaterialDetailsAsync(string apiBaseUrl, int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _mineralsService.GetMineralTreeForLang(id);
            if (!response.IsSuccess || response.Result is null)
                return null;

            var m = response.Result;
            var images = new List<string>();
            if (!string.IsNullOrWhiteSpace(m.MineralsImage))
                images.Add(PublicMediaUrls.MineralImage(apiBaseUrl, m.MineralsImage));

            return new MaterialDetailsViewModel
            {
                Hero = new DetailHeroViewModel
                {
                    Title = m.Name ?? string.Empty,
                    ImageSrc = images.FirstOrDefault()
                },
                Description = m.Description ?? string.Empty,
                GalleryImages = images,
                Properties = m.Properties?.Select(p => new MaterialPropertyViewModel
                {
                    Title = p.Title ?? string.Empty,
                    Description = p.Description ?? string.Empty
                }).ToList() ?? [],
                Industries = m.Industries?.Select(i => new MaterialIndustryViewModel
                {
                    Title = i.Title ?? string.Empty,
                    ImageSrc = PublicMediaUrls.MineralImage(apiBaseUrl, i.industryImage)
                }).ToList() ?? []
            };
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning(ex, "Mineral {Id} not found", id);
            return null;
        }
    }

    public async Task<MiningMapsSectionViewModel> LoadMiningMapsAsync(string apiBaseUrl, bool isRtl, CancellationToken cancellationToken = default)
    {
        var model = new MiningMapsSectionViewModel
        {
            SectionTitle = isRtl ? "مناطق التعدين" : "Mining areas"
        };

        try
        {
            var maps = await _miningAreaMapService.GetAllAsync();
            model.Items = maps.Select(m => new MiningMapItemViewModel
            {
                Id = m.Id,
                Title = isRtl ? m.Title : m.TitleEn,
                SubTitle = isRtl ? m.SubTitle : m.SubTitleEn,
                Description = isRtl ? m.Description ?? string.Empty : m.DescriptionEn ?? string.Empty,
                ImageSrc = PublicMediaUrls.MiningMapImage(apiBaseUrl, m.ImageUrl)
            }).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load mining area maps");
        }

        return model;
    }

    public SearchScaffoldViewModel BuildSearchScaffold(bool isRtl, IConfiguration configuration)
    {
        var section = configuration.GetSection("AlgoliaConfig");
        var appId = section["AppId"];
        var searchKey = section["SearchAPIKey"];
        var index = section["Index"];
        var enabled = !string.IsNullOrWhiteSpace(appId) && !string.IsNullOrWhiteSpace(searchKey);

        return new SearchScaffoldViewModel
        {
            Enabled = enabled,
            AppId = appId,
            SearchApiKey = searchKey,
            IndexName = index,
            ResultsUrl = "/Public/Search",
            Placeholder = isRtl ? "ابحث في المرصد..." : "Search the observatory...",
            Hint = isRtl
                ? "اقتراحات فورية أثناء الكتابة — اضغط بحث لعرض كل النتائج."
                : "Live suggestions while typing — press Search for full results."
        };
    }

    private async Task<PagedListViewModel<InvestmentCardViewModel>> LoadInvestmentCardsPageAsync(
        string apiBaseUrl, int page, int size, CancellationToken cancellationToken)
    {
        try
        {
            var paged = await _investmentService.GetApprovedInvestmentOpportunities(page, size);
            var ar = IsArabic;
            return new PagedListViewModel<InvestmentCardViewModel>
            {
                Page = paged.Page,
                PageSize = paged.PageSize,
                TotalPages = paged.TotalPages,
                TotalRecords = paged.TotalRecords,
                Items = paged.data?.Select(x => new InvestmentCardViewModel
                {
                    Id = x.Id,
                    Title = ar ? x.Title : x.TitleEn,
                    ExtraDetails = ar ? x.ExtraDetails : x.ExtraDetailsEn,
                    ImageSrc = PublicMediaUrls.InvestmentImage(apiBaseUrl, x.Image)
                }).ToList() ?? []
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load investments");
            return new PagedListViewModel<InvestmentCardViewModel>();
        }
    }

    private static PagedListViewModel<StudyCardViewModel> MapStudyPage(
        MiningObservatory.DAL.Models.PagedEntityResponseDto<MiningObservatory.BLL.DTOs.Study.StudyResponseDTOUI> paged,
        string apiBaseUrl) =>
        new()
        {
            Page = paged.Page,
            PageSize = paged.PageSize,
            TotalRecords = paged.TotalRecords,
            TotalPages = paged.TotalPages > 0
                ? paged.TotalPages
                : (paged.TotalRecords > 0 && paged.PageSize > 0
                    ? (int)Math.Ceiling(paged.TotalRecords / (double)paged.PageSize)
                    : 1),
            Items = paged.data?.Select(s => new StudyCardViewModel
            {
                Id = s.Id,
                CategoryId = s.CategoryId,
                Title = s.StudyName ?? string.Empty,
                Summary = Truncate(s.Body, 200),
                PublishDate = s.PublishDate,
                ImageSrc = PublicMediaUrls.StudyImage(apiBaseUrl, s.ImagePath),
                CoverImageSrc = PublicMediaUrls.StudyImage(apiBaseUrl, s.CoverImagePath),
                CategoryName = s.Category?.Name,
                CategoryImageSrc = PublicMediaUrls.StudyImage(apiBaseUrl, s.Category?.Image)
            }).ToList() ?? []
        };

    public async Task<IReadOnlyList<FacilityMapMarkerViewModel>> LoadFacilityMapMarkersAsync(
        string apiBaseUrl,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var paged = await _companyProfileService.GetPagedApprovedCompanyProfileAsync(1, 200);
            return paged.data?
                .Where(c => c.Latitude is > 0 && c.Longitude is > 0)
                .Select(c => new FacilityMapMarkerViewModel
                {
                    Id = c.Id,
                    CompanyUserId = c.CompanyId ?? string.Empty,
                    CompanyName = c.CompanyName ?? string.Empty,
                    ImageSrc = PublicMediaUrls.CompanyImage(apiBaseUrl, c.ProfileImage),
                    Latitude = c.Latitude ?? 0,
                    Longitude = c.Longitude ?? 0,
                    ProfileUrl = $"/Public/Business/Company?id={Uri.EscapeDataString(c.CompanyId ?? string.Empty)}"
                })
                .ToList() ?? [];
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load facility map markers");
            return [];
        }
    }

    private static SectionMetricsViewModel MapSection(CreateSectionDTOUI section)
    {
        var firstGraph = section.Graphs?.FirstOrDefault();
        return new()
        {
            Title = section.Title ?? string.Empty,
            Description = section.Description ?? string.Empty,
            ShowChartPanel = firstGraph != null && !string.IsNullOrWhiteSpace(firstGraph.GrapRawData),
            ChartOptionsJson = firstGraph?.GrapRawData,
            ChartType = firstGraph?.ChartType,
            ChartTitleConfigJson = firstGraph?.GrapTitleConfig,
            ChartLegendConfigJson = firstGraph?.LegendConfig,
            Cards = section.Cards?.Select(c => new MetricCardViewModel
            {
                MainTitle = c.MainTitle ?? string.Empty,
                Value = c.Value,
                Subtitle = c.Subtitle ?? string.Empty
            }).ToList() ?? []
        };
    }

    private static string Truncate(string? text, int max)
    {
        if (string.IsNullOrEmpty(text) || text.Length <= max)
            return text ?? string.Empty;
        return text[..max] + "…";
    }
}
