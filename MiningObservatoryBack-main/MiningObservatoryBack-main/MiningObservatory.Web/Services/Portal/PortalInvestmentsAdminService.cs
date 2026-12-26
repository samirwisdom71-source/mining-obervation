using MiningObservatory.BLL.DTOs.Company;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Models;
using MiningObservatory.Web.Areas.Portal.Models.Cms;
using MiningObservatory.Web.Infrastructure;

namespace MiningObservatory.Web.Services.Portal;

public sealed class PortalInvestmentsAdminService : IPortalInvestmentsAdminService
{
    private readonly IInvestmentOpportunitiesService _investments;
    private readonly MiningObservatory.BLL.Interfaces.ICacheService _cache;

    public PortalInvestmentsAdminService(
        IInvestmentOpportunitiesService investments,
        MiningObservatory.BLL.Interfaces.ICacheService cache)
    {
        _investments = investments;
        _cache = cache;
    }

    public Task<PagedEntityResponseDto<InvestmentOpportunities>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default) =>
        _investments.GetPagedInvestmentOpportunitiesAsync(page, pageSize);

    public async Task<PortalInvestmentEditModel> LoadEditModelAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _investments.GetById(id);
        return new PortalInvestmentEditModel
        {
            Id = entity.Id,
            Title = entity.Title,
            TitleEn = entity.TitleEn,
            ExtraDetails = entity.ExtraDetails,
            ExtraDetailsEn = entity.ExtraDetailsEn,
            Body = entity.body,
            BodyEn = entity.bodyEn,
            TotalImports = string.IsNullOrWhiteSpace(entity.TotalImports) ? null : entity.TotalImports,
            TotalExports = string.IsNullOrWhiteSpace(entity.TotalExports) ? null : entity.TotalExports,
            ImagePath = entity.Image,
            CoverImagePath = entity.ImageCoverPath
        };
    }

    public async Task<int> SaveAsync(PortalInvestmentEditModel model, CancellationToken cancellationToken = default)
    {
        var dto = new InvestmentOpportunitiesDto
        {
            Id = model.Id,
            Title = model.Title,
            TitleEn = model.TitleEn,
            ExtraDetails = model.ExtraDetails,
            ExtraDetailsEn = model.ExtraDetailsEn,
            Body = model.Body,
            BodyEn = model.BodyEn,
            TotalImports = model.TotalImports,
            TotalExports = model.TotalExports,
            ImagePath = model.ImagePath,
            CoverImagePath = model.CoverImagePath,
            Image = BrowserFormFile.FromBrowser(model.Image),
            CoverImage = BrowserFormFile.FromBrowser(model.CoverImage)
        };

        if (model.Id <= 0)
        {
            if (model.Image is null || model.CoverImage is null)
                throw new InvalidOperationException("Investment image and cover are required.");
            var created = await _investments.AddInvestmentOpportunitiesAsync(dto);
            var newId = created.Id ?? 0;
            if (newId > 0)
                await _investments.ToggleInvestmentOpportunitiesVisibilityAsync(newId, true);
            PublicCacheBuster.BustBusinessIndex(_cache);
            return newId;
        }

        await _investments.UpdateInvestmentOpportunitiesAsync(dto, model.Id);
        PublicCacheBuster.BustBusinessIndex(_cache);
        return model.Id;
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        _investments.DeleteInvestmentOpportunitiesAsync(id);

    public async Task TogglePublishAsync(int id, bool published, CancellationToken cancellationToken = default)
    {
        await _investments.ToggleInvestmentOpportunitiesVisibilityAsync(id, published);
        PublicCacheBuster.BustBusinessIndex(_cache);
    }
}
