using MiningObservatory.BLL.DTOs.MiningAreaMap;
using MiningObservatory.BLL.DTOs.MiningAreaMap.update;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Models;
using MiningObservatory.Web.Areas.Portal.Models.Cms;
using MiningObservatory.Web.Infrastructure;

namespace MiningObservatory.Web.Services.Portal;

public sealed class PortalMapsAdminService : IPortalMapsAdminService
{
    private readonly IMiningAreaMapService _maps;

    public PortalMapsAdminService(IMiningAreaMapService maps) => _maps = maps;

    public Task<PagedEntityResponseDto<MiningAreaMap>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default) =>
        _maps.GetPagedResponseAsync(page, pageSize);

    public async Task<PortalMapEditModel> LoadEditModelAsync(int id, CancellationToken cancellationToken = default)
    {
        var map = await _maps.GetByIdAsync(id);
        if (map is null)
            throw new InvalidOperationException("Map not found.");

        return new PortalMapEditModel
        {
            Id = map.Id,
            Title = map.Title,
            TitleEn = map.TitleEn,
            SubTitle = map.SubTitle,
            SubTitleEn = map.SubTitleEn,
            Description = map.Description ?? "",
            DescriptionEn = map.DescriptionEn ?? "",
            ImageUrl = map.ImageUrl
        };
    }

    public async Task<int> SaveAsync(PortalMapEditModel model, CancellationToken cancellationToken = default)
    {
        if (model.Id <= 0)
        {
            if (model.Image is null)
                throw new InvalidOperationException("Map image is required.");

            var created = await _maps.CreateAsync(new CreateMiningAreaMapDto
            {
                Title = model.Title,
                TitleEn = model.TitleEn,
                SubTitle = model.SubTitle,
                SubTitleEn = model.SubTitleEn,
                Description = model.Description,
                DescriptionEn = model.DescriptionEn,
                Image = BrowserFormFile.FromBrowser(model.Image)!
            });
            return created.Id;
        }

        await _maps.UpdateAsync(new UpdateMiningAreaMapDto
        {
            Id = model.Id,
            Title = model.Title,
            TitleEn = model.TitleEn,
            SubTitle = model.SubTitle,
            SubTitleEn = model.SubTitleEn,
            Description = model.Description,
            DescriptionEn = model.DescriptionEn,
            ImageUrl = model.ImageUrl ?? "",
            Image = BrowserFormFile.FromBrowser(model.Image)
        });
        return model.Id;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var map = await _maps.GetByIdAsync(id);
        if (map is not null)
            await _maps.DeleteAsync(map);
    }
}
