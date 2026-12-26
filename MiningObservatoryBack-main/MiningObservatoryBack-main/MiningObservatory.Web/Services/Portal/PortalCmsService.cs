using MiningObservatory.BLL.DTOs.Section;
using MiningObservatory.BLL.DTOs.Static;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.DAL.Exceptions;
using MiningObservatory.DAL.Models.Section;
using MiningObservatory.Web.Areas.Portal.Models.Cms;
using MiningObservatory.Web.Infrastructure;
using MiningObservatory.Web.Infrastructure.Caching;

namespace MiningObservatory.Web.Services.Portal;

public sealed class PortalCmsService : IPortalCmsService
{
    private readonly ISectionService _sectionService;
    private readonly IStaticService _staticService;
    private readonly ICacheService _cache;
    private readonly ILogger<PortalCmsService> _logger;

    public PortalCmsService(ISectionService sectionService, IStaticService staticService, ICacheService cache, ILogger<PortalCmsService> logger)
    {
        _sectionService = sectionService;
        _staticService = staticService;
        _cache = cache;
        _logger = logger;
    }

    public async Task<PortalSectionEditModel> LoadSectionAsync(string staticId, CancellationToken cancellationToken = default)
    {
        var model = new PortalSectionEditModel { StaticId = staticId };
        try
        {
            var data = await _sectionService.GetSectionDataAsync(staticId);
            if (data is null)
            {
                _logger.LogInformation("Section {StaticId} not found — empty editor.", staticId);
                return model;
            }

            model.Title = data.Title ?? "";
            model.TitleEn = data.TitleEn ?? "";
            model.Description = data.Description ?? "";
            model.DescriptionEn = data.DescriptionEn ?? "";
            model.Cards = data.Cards?.Select(c => new PortalMetricCardModel
            {
                MainTitle = c.MainTitle ?? "",
                MainTitleEn = c.MainTitleEn ?? "",
                Subtitle = c.Subtitle ?? "",
                SubtitleEn = c.SubtitleEn ?? "",
                Value = c.Value,
                CategoryCode = c.CategoryCode,
                Purpose = c.Purpose ?? "",
                PurposeEn = c.PurposeEn ?? "",
                ReportingYear = c.ReportingYear,
                DisplayOrder = c.DisplayOrder,
                IsActive = c.IsActive
            }).ToList() ?? [];
            var graph = data.Graphs?.FirstOrDefault();
            if (graph is not null)
            {
                model.ChartType = graph.ChartType ?? "bar";
                model.ChartRawDataJson = graph.GrapRawData ?? "[]";
            }
        }
        catch (NotFoundException)
        {
            _logger.LogInformation("Section {StaticId} not found — empty editor.", staticId);
        }

        return model;
    }

    public async Task SaveSectionAsync(PortalSectionEditModel model, CancellationToken cancellationToken = default)
    {
        var dto = new CreateSectionDTO
        {
            Title = model.Title,
            TitleEn = model.TitleEn,
            Description = model.Description,
            DescriptionEn = model.DescriptionEn,
            Cards = model.Cards.Select(c => new CardDto
            {
                MainTitle = c.MainTitle,
                MainTitleEn = c.MainTitleEn,
                Subtitle = c.Subtitle,
                SubtitleEn = c.SubtitleEn,
                Value = c.Value,
                CategoryCode = c.CategoryCode,
                Purpose = c.Purpose,
                PurposeEn = c.PurposeEn,
                ReportingYear = c.ReportingYear,
                DisplayOrder = c.DisplayOrder,
                IsActive = c.IsActive
            }).ToList(),
            Graph =
            [
                new GraphDto
                {
                    Title = " ",
                    TitleEn = " ",
                    ChartType = string.IsNullOrWhiteSpace(model.ChartType) ? "bar" : model.ChartType,
                    GrapRawData = string.IsNullOrWhiteSpace(model.ChartRawDataJson) ? "[]" : model.ChartRawDataJson,
                    Rows = []
                }
            ]
        };

        await _sectionService.CreateSectionDataAsync(model.StaticId, dto);
        PublicCacheBuster.BustSection(_cache, model.StaticId);
        PublicCacheBuster.BustHome(_cache);
    }

    public async Task<PortalNumberSectionEditModel> LoadNumberSectionAsync(string staticId, CancellationToken cancellationToken = default)
    {
        var model = new PortalNumberSectionEditModel { StaticId = staticId };
        try
        {
            var data = await _sectionService.GetNumberSection(staticId);
            model.Title = data.Title ?? "";
            model.TitleEn = data.TitleEn ?? "";
            model.Description = data.Description ?? "";
            model.DescriptionEn = data.DescriptionEn ?? "";
            model.Cards = data.SectionNumbers.Select(n => new PortalNumberCardModel
            {
                Id = n.Id,
                Title = n.Title,
                TitleEn = n.TitleEn,
                StatisticsSummary = n.StatisticsSummary ?? "",
                Icon = n.Icon ?? ""
            }).ToList();
        }
        catch (NotFoundException)
        {
            _logger.LogInformation("Number section {StaticId} not found — empty editor.", staticId);
        }

        return model;
    }

    public async Task SaveNumberSectionAsync(PortalNumberSectionEditModel model, CancellationToken cancellationToken = default)
    {
        var dto = new NumberSectionDto
        {
            Title = model.Title,
            TitleEn = model.TitleEn,
            Description = model.Description,
            DescriptionEn = model.DescriptionEn,
            StaticIdentifier = model.StaticId,
            SectionNumbers = model.Cards.Select(c => new NumberSectionCardDTO
            {
                Id = c.Id,
                Title = c.Title,
                TitleEn = c.TitleEn,
                StatisticsSummary = c.StatisticsSummary,
                Icon = c.Icon,
                Number = 0
            }).ToList()
        };

        await _sectionService.AddNumberSection(model.StaticId, dto);
        PublicCacheBuster.BustSection(_cache, model.StaticId);
        PublicCacheBuster.BustHome(_cache);
    }

    public Task DeleteNumberCardAsync(int id, CancellationToken cancellationToken = default) =>
        _sectionService.DeleteSectionNumber(id);

    public async Task<PortalPageHeaderEditModel> LoadPageHeaderAsync(string pageId, CancellationToken cancellationToken = default)
    {
        var model = new PortalPageHeaderEditModel { PageIdentifier = pageId };
        try
        {
            var response = await _staticService.GetPageHeaderAsync(pageId);
            if (response.Result is not null)
            {
                model.Id = response.Result.Id;
                model.Title = response.Result.Title ?? "";
                model.TitleEn = response.Result.TitleEn ?? "";
                model.Content = response.Result.Content ?? "";
                model.ContentEn = response.Result.ContentEn ?? "";
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Page header {PageId} load issue.", pageId);
        }

        return model;
    }

    public async Task<(bool Success, string? Error)> SavePageHeaderAsync(PortalPageHeaderEditModel model, CancellationToken cancellationToken = default)
    {
        var dto = new PageHeaderDto
        {
            Id = model.Id,
            PageIdentifier = model.PageIdentifier,
            Title = model.Title,
            TitleEn = model.TitleEn,
            Content = model.Content,
            ContentEn = model.ContentEn
        };

        var response = await _staticService.UpdatePageHeaderAsync(dto);
        if (response.IsSuccess)
        {
            PublicCacheBuster.BustPageHeader(_cache, model.PageIdentifier);
            return (true, null);
        }

        return (false, response.ErrorMessage ?? "Save failed");
    }
}
