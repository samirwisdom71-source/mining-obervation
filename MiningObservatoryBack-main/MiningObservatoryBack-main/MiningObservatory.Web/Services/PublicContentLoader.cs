using Microsoft.AspNetCore.Http;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.BLL.DTOs.Study;
using MiningObservatory.DAL.Exceptions;
using MiningObservatory.DAL.Entities;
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
    private readonly ISiteContentService _siteContent;
    private readonly ICacheServiceBridge _cache;
    private readonly IPublicMediaResolver _media;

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
        ILogger<PublicContentLoader> logger,
        ISiteContentService siteContent,
        ICacheServiceBridge cache,
        IPublicMediaResolver media)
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
        _siteContent = siteContent;
        _cache = cache;
        _media = media;
    }

    private string Media(string apiBaseUrl, PublicMediaKind kind, string? fileName) =>
        _media.ResolveImageUrl(apiBaseUrl, kind, fileName);

    private bool IsArabic =>
        System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName
            .Equals("ar", StringComparison.OrdinalIgnoreCase);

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
            if (section is null)
                return null;
            return await MapSectionAsync(section, IsArabic);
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

    public async Task<SectionMetricsViewModel?> LoadSectionMetricsCardsOnlyAsync(string staticId, CancellationToken cancellationToken = default)
    {
        try
        {
            var section = await _sectionService.GetSectionCardsForLanAsync(staticId);
            if (section is null)
                return null;
            return await MapSectionAsync(section, IsArabic);
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning(ex, "Section not found: {StaticId}", staticId);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load section cards {StaticId}", staticId);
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
                ImageSrc = Media(apiBaseUrl, PublicMediaKind.News, n.ImageUrl)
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
            model.Items = paged.data?
                .Where(m => m.Visible && m.Approved)
                .OrderBy(m => m.DisplayOrder)
                .Select(m => new MaterialCardViewModel
            {
                Id = m.Id,
                Name = m.Name ?? string.Empty,
                MineralsImage = m.MineralsImage,
                ImageSrc = Media(apiBaseUrl, PublicMediaKind.Mineral, m.MineralsImage)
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
                    ImageSrc = Media(apiBaseUrl, PublicMediaKind.Study, study.CoverImagePath ?? study.ImagePath),
                    PublishedDate = study.PublishDate
                },
                Body = PublicRichText.Sanitize(study.Body),
                CategoryName = study.Category?.Name,
                Attachments = study.Attachments?
                    .Where(a => StudyAttachmentPublicationRules.IsPubliclyVisible(a.Visible, a.PublicationStatus, a.RequiresPdfConversion))
                    .Select(a => MapAttachment(apiBaseUrl, a, isRtl))
                    .ToList() ?? []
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
        var culture = isRtl ? "ar" : "en";
        return await _cache.GetOrCreateAsync(
            $"pub:business:index:{culture}:{page}:{size}",
            async () =>
            {
                var header = await LoadPageHeaderAsync(PublicStaticIds.Pages.BusinessSectorPageHeader, cancellationToken);
                var companies = await LoadApprovedCompaniesAsync(apiBaseUrl, page, size, isRtl, cancellationToken);
                var investments = await LoadInvestmentCardsPageAsync(apiBaseUrl, page, size, cancellationToken);
                var whyInvest = await LoadWhyInvestAsync(isRtl, cancellationToken);

                return new BusinessIndexViewModel
                {
                    IsRtl = isRtl,
                    PageHeader = header ?? new PageHeaderViewModel(),
                    WhyInvest = whyInvest,
                    Companies = companies,
                    Investments = investments
                };
            },
            TimeSpan.FromMinutes(2));
    }

    private async Task<BusinessWhyInvestViewModel> LoadWhyInvestAsync(bool isRtl, CancellationToken cancellationToken)
    {
        var title = await _siteContent.GetUiLabelAsync("business-why-invest-title", isRtl, "", "");
        var items = new List<string>();
        for (var i = 1; i <= 5; i++)
        {
            var bullet = await _siteContent.GetUiLabelAsync($"business-why-invest-{i}", isRtl, "", "");
            if (!string.IsNullOrWhiteSpace(bullet))
                items.Add(bullet.Trim());
        }

        return new BusinessWhyInvestViewModel
        {
            Title = string.IsNullOrWhiteSpace(title) ? null : title.Trim(),
            Items = items
        };
    }

    public async Task<PagedListViewModel<CompanyCardViewModel>> LoadApprovedCompaniesAsync(
        string apiBaseUrl, int page, int size, CancellationToken cancellationToken = default) =>
        await LoadApprovedCompaniesAsync(apiBaseUrl, page, size, IsArabic, cancellationToken);

    public async Task<PagedListViewModel<CompanyCardViewModel>> LoadApprovedCompaniesAsync(
        string apiBaseUrl, int page, int size, bool isRtl, CancellationToken cancellationToken = default)
    {
        try
        {
            var paged = await _companyProfileService.GetPagedApprovedCompanyProfileAsync(page, size);
            var projectsLabel = isRtl ? "مشاريع" : "Projects";
            var productsLabel = isRtl ? "منتجات" : "Products";
            return new PagedListViewModel<CompanyCardViewModel>
            {
                Page = paged.Page,
                PageSize = paged.PageSize,
                TotalPages = paged.TotalPages,
                TotalRecords = paged.TotalRecords,
                Items = paged.data?.Select(c =>
                {
                    var name = PublicLocalizedText.Pick(isRtl, c.CompanyName, c.CompanyNameEn);
                    return new CompanyCardViewModel
                    {
                        Id = c.Id,
                        CompanyUserId = c.CompanyId ?? string.Empty,
                        Name = name ?? string.Empty,
                        NoProject = c.NoProject,
                        NoProduct = c.NoProduct,
                        ImageSrc = Media(apiBaseUrl, PublicMediaKind.Company, c.ProfileImage),
                        ProjectsLabel = projectsLabel,
                        ProductsLabel = productsLabel
                    };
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
            var relatedCompanies = await LoadApprovedCompaniesAsync(apiBaseUrl, 1, 4, isRtl, cancellationToken);
            var relatedInvestments = await LoadInvestmentCardsPageAsync(apiBaseUrl, 1, 3, cancellationToken);

            return new CompanyProfilePageViewModel
            {
                IsRtl = isRtl,
                ApiBaseUrl = apiBaseUrl,
                Hero = new DetailHeroViewModel
                {
                    Title = string.IsNullOrWhiteSpace(profile.CompanyName)
                        ? (isRtl ? "ملف الشركة" : "Company profile")
                        : profile.CompanyName,
                    ImageSrc = Media(apiBaseUrl, PublicMediaKind.Company, profile.ProfileImage)
                },
                Description = PublicRichText.Sanitize(profile.CompanyDescription),
                ProjectProductDescription = string.IsNullOrWhiteSpace(profile.ProjectProducDescription)
                    ? null
                    : PublicRichText.Sanitize(profile.ProjectProducDescription),
                NoProject = profile.NoProject,
                NoProduct = profile.NoProduct,
                Views = profile.Views,
                Latitude = profile.Latitude,
                Longitude = profile.Longitude,
                WebsiteUrl = profile.WebsiteUrl,
                ContactEmail = profile.ContactEmail,
                ContactPhone = profile.ContactPhone,
                Industry = profile.Industry,
                Activity = profile.Activity,
                LicenseInfo = profile.LicenseInfo,
                Products = profile.Products?.Select(p => new CompanyProductViewModel
                {
                    Id = p.Id,
                    Title = p.Title ?? string.Empty,
                    ImageSrc = Media(apiBaseUrl, PublicMediaKind.Company, p.ProjectImage)
                }).Where(p => !string.IsNullOrWhiteSpace(p.Title) || !string.IsNullOrWhiteSpace(p.ImageSrc)).ToList() ?? [],
                ProjectImages = profile.CompanyProjects?
                    .Select(img => Media(apiBaseUrl, PublicMediaKind.Company, img))
                    .Where(u => !string.IsNullOrEmpty(u))
                    .ToList() ?? [],
                RelatedCompanies = relatedCompanies.Items
                    .Where(c => !string.Equals(c.CompanyUserId, companyUserId, StringComparison.OrdinalIgnoreCase))
                    .Take(3)
                    .ToList(),
                RelatedInvestments = relatedInvestments.Items.Take(3).ToList()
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

            var ar = isRtl;
            static string Pick(bool preferAr, string? a, string? b) =>
                !string.IsNullOrWhiteSpace(preferAr ? a : b) ? (preferAr ? a! : b!) : (preferAr ? b : a) ?? string.Empty;

            var imports = string.IsNullOrWhiteSpace(entity.TotalImports) ? null : entity.TotalImports.Trim();
            var exports = string.IsNullOrWhiteSpace(entity.TotalExports) ? null : entity.TotalExports.Trim();

            return new InvestmentDetailsViewModel
            {
                IsRtl = isRtl,
                Hero = new DetailHeroViewModel
                {
                    Title = Pick(ar, entity.Title, entity.TitleEn),
                    ImageSrc = Media(apiBaseUrl, PublicMediaKind.Investment, entity.ImageCoverPath ?? entity.Image)
                },
                Body = PublicRichText.Sanitize(Pick(ar, entity.body, entity.bodyEn)),
                TotalImports = imports,
                TotalExports = exports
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
                    ImageSrc = Media(apiBaseUrl, PublicMediaKind.News, news.CoverImagePath ?? news.ImageUrl),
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
            var visibleItems = paged.data?
                .Where(m => m.Visible && m.Approved)
                .OrderBy(m => m.DisplayOrder)
                .ToList() ?? [];
            model.Items = new PagedListViewModel<MaterialCardViewModel>
            {
                Page = paged.Page,
                PageSize = paged.PageSize,
                TotalPages = paged.TotalPages,
                TotalRecords = visibleItems.Count,
                Items = visibleItems.Select(m => new MaterialCardViewModel
                {
                    Id = m.Id,
                    Name = m.Name ?? string.Empty,
                    ImageSrc = Media(apiBaseUrl, PublicMediaKind.Mineral, m.MineralsImage)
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
            if (!m.Visible || !m.Approved)
                return null;

            var images = new List<string>();
            if (!string.IsNullOrWhiteSpace(m.MineralsImage))
                images.Add(Media(apiBaseUrl, PublicMediaKind.Mineral, m.MineralsImage));

            return new MaterialDetailsViewModel
            {
                Hero = new DetailHeroViewModel
                {
                    Title = m.Name ?? string.Empty,
                    ImageSrc = images.FirstOrDefault()
                },
                Description = PublicRichText.Sanitize(m.Description),
                GeologicalDescription = PublicRichText.Sanitize(m.GeologicalDescription),
                LocationDescription = PublicRichText.Sanitize(m.LocationDescription),
                MapReference = m.MapReference,
                ReferenceSource = m.ReferenceSource,
                VerifiedBy = m.VerifiedBy,
                LastReviewed = m.LastReviewed,
                Status = m.Status,
                GalleryImages = images,
                Properties = m.Properties?.Select(p => new MaterialPropertyViewModel
                {
                    Title = p.Title ?? string.Empty,
                    Description = PublicRichText.Sanitize(p.Description)
                }).ToList() ?? [],
                Industries = m.Industries?.Select(i => new MaterialIndustryViewModel
                {
                    Title = i.Title ?? string.Empty,
                    ImageSrc = Media(apiBaseUrl, PublicMediaKind.Mineral, i.industryImage)
                }).ToList() ?? [],
                Locations = m.Locations?.Select(l => new MaterialLocationViewModel
                {
                    LocationDescription = PublicRichText.Sanitize(l.LocationDescription),
                    Governorate = l.Governorate,
                    Region = l.Region,
                    GisReference = l.GisReference,
                    MapLayer = l.MapLayer,
                    Latitude = l.Latitude,
                    Longitude = l.Longitude,
                    ReferenceSource = l.ReferenceSource
                }).ToList() ?? [],
                OreGrades = m.OreGrades?.Select(g => new MaterialOreGradeViewModel
                {
                    OreGrade = g.OreGrade,
                    Unit = g.Unit,
                    Source = g.Source,
                    VerifiedDate = g.VerifiedDate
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
                Title = PublicLocalizedText.Pick(isRtl, m.Title, m.TitleEn),
                SubTitle = PublicLocalizedText.Pick(isRtl, m.SubTitle, m.SubTitleEn),
                Description = PublicLocalizedText.Pick(isRtl, m.Description, m.DescriptionEn),
                ImageSrc = Media(apiBaseUrl, PublicMediaKind.MiningMap, m.ImageUrl)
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
                    Title = PublicLocalizedText.Pick(ar, x.Title, x.TitleEn),
                    ExtraDetails = PublicLocalizedText.Pick(ar, x.ExtraDetails, x.ExtraDetailsEn),
                    ImageSrc = Media(apiBaseUrl, PublicMediaKind.Investment, x.Image)
                }).ToList() ?? []
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load investments");
            return new PagedListViewModel<InvestmentCardViewModel>();
        }
    }

    private PagedListViewModel<StudyCardViewModel> MapStudyPage(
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
                Summary = PublicRichText.PlainText(s.Body, 200),
                PublishDate = s.PublishDate,
                ImageSrc = Media(apiBaseUrl, PublicMediaKind.Study, s.ImagePath),
                CoverImageSrc = Media(apiBaseUrl, PublicMediaKind.Study, s.CoverImagePath),
                CategoryName = s.Category?.Name,
                CategoryImageSrc = Media(apiBaseUrl, PublicMediaKind.Study, s.Category?.Image)
            }).ToList() ?? []
        };

    public async Task<IReadOnlyList<FacilityMapMarkerViewModel>> LoadFacilityMapMarkersAsync(
        string apiBaseUrl,
        bool isRtl = true,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var rows = await _companyProfileService.GetApprovedMapMarkersAsync(150);
            return rows
                .Select(c =>
                {
                    var layer = c.LayerType;
                    var name = PublicLocalizedText.Pick(isRtl, c.CompanyName, c.CompanyNameEn);
                    return new FacilityMapMarkerViewModel
                    {
                        Id = c.Id,
                        CompanyUserId = c.CompanyId ?? string.Empty,
                        CompanyName = name ?? string.Empty,
                        ImageSrc = Media(apiBaseUrl, PublicMediaKind.Company, c.ProfileImage),
                        Latitude = c.Latitude ?? 0,
                        Longitude = c.Longitude ?? 0,
                        ProfileUrl = $"/Public/Business/Company?id={Uri.EscapeDataString(c.CompanyId ?? string.Empty)}",
                        LayerType = (int)layer,
                        LayerLabel = FacilityLayerLabels.Label(layer, isRtl)
                    };
                })
                .ToList();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load facility map markers");
            return [];
        }
    }

    public Task<AboutObservatoryViewModel> LoadAboutObservatoryAsync(string apiBaseUrl, bool isRtl, CancellationToken cancellationToken = default) =>
        _siteContent.GetAboutAssetAsync(apiBaseUrl, isRtl, cancellationToken);

    private async Task<SectionMetricsViewModel> MapSectionAsync(CreateSectionDTOUI section, bool isRtl)
    {
        var firstGraph = section.Graphs?.FirstOrDefault();
        var cards = section.Cards?
            .OrderBy(c => c.DisplayOrder)
            .Select(c => new MetricCardViewModel
            {
                MainTitle = ApplyTransactionsLabelSync(c.MainTitle, isRtl),
                Value = c.Value,
                Subtitle = c.Subtitle ?? string.Empty,
                CategoryCode = c.CategoryCode,
                Purpose = c.Purpose,
                ReportingYear = c.ReportingYear,
                DisplayOrder = c.DisplayOrder
            }).ToList() ?? [];

        var years = cards.Where(c => c.ReportingYear.HasValue).Select(c => c.ReportingYear!.Value).Distinct().ToList();
        var transactionsLabel = await _siteContent.GetUiLabelAsync(
            SiteContentService.TransactionsLabelKey,
            isRtl,
            "مؤشر تشغيلي",
            "Operational indicator");

        return new()
        {
            Title = section.Title ?? string.Empty,
            Description = section.Description ?? string.Empty,
            ShowChartPanel = firstGraph != null && !string.IsNullOrWhiteSpace(firstGraph.GrapRawData),
            ChartOptionsJson = firstGraph?.GrapRawData,
            ChartType = firstGraph?.ChartType,
            ChartTitleConfigJson = firstGraph?.GrapTitleConfig,
            ChartLegendConfigJson = firstGraph?.LegendConfig,
            Cards = cards,
            AggregateTotal = cards.Count > 0 ? cards.Sum(c => c.Value) : null,
            ReportingYear = years.Count == 1 ? years[0] : null,
            TransactionsLabel = transactionsLabel
        };
    }

    private string ApplyTransactionsLabelSync(string? title, bool isRtl)
    {
        if (string.IsNullOrWhiteSpace(title))
            return string.Empty;
        if (title.Contains("Transaction", StringComparison.OrdinalIgnoreCase)
            || title.Contains("معاملات", StringComparison.OrdinalIgnoreCase)
            || title.Contains("المعاملات", StringComparison.OrdinalIgnoreCase))
        {
            // Prefer culture-safe neutral label; async label is applied at section level when available.
            return isRtl ? "مؤشر تشغيلي" : "Operational indicator";
        }
        return title;
    }

    private static string Truncate(string? text, int max)
    {
        if (string.IsNullOrEmpty(text) || text.Length <= max)
            return text ?? string.Empty;
        return text[..max] + "...";
    }

    private static AttachmentViewModel MapAttachment(string apiBaseUrl, StudyAttachmentUIDto attachment, bool isRtl)
    {
        var publicPath = !string.IsNullOrWhiteSpace(attachment.PublishedPdfPath)
            ? attachment.PublishedPdfPath
            : attachment.FilePath;
        var contentType = attachment.ContentType ?? string.Empty;
        var extension = Path.GetExtension(publicPath ?? attachment.FileName)?.ToLowerInvariant();
        var isPdf = contentType.Equals("application/pdf", StringComparison.OrdinalIgnoreCase) || extension == ".pdf";
        var isImage = contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase)
            || extension is ".jpg" or ".jpeg" or ".png" or ".webp" or ".gif";
        var downloadUrl = PublicMediaUrls.AttachmentDownload(apiBaseUrl, publicPath);
        // Inline URL keeps the browser rendering PDFs/images instead of forcing a download.
        var inlineUrl = PublicMediaUrls.AttachmentDownload(apiBaseUrl, publicPath, inline: true);

        return new AttachmentViewModel
        {
            FileName = attachment.FileName ?? string.Empty,
            Description = attachment.Description ?? string.Empty,
            ContentType = contentType,
            DownloadUrl = downloadUrl,
            OpenUrl = isPdf || isImage ? inlineUrl : downloadUrl,
            ViewerUrl = isPdf ? inlineUrl : null,
            IsPdf = isPdf,
            IsImage = isImage,
            RequiresPdfConversion = attachment.RequiresPdfConversion,
            // Only flag "awaiting PDF" while no published PDF replacement exists; once the
            // attachment is Published with a PublishedPdfPath the badge would be misleading.
            StatusLabel = attachment.RequiresPdfConversion
                          && attachment.PublicationStatus != StudyAttachmentPublicationStatus.Published
                ? (isRtl ? "بانتظار تحويل PDF" : "Awaiting PDF conversion")
                : string.Empty
        };
    }
}
