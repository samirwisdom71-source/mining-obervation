using MiningObservatory.BLL.DTOs.Minerals;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Models;
using MiningObservatory.Web.Areas.Portal.Models.Cms;
using MiningObservatory.Web.Infrastructure;

namespace MiningObservatory.Web.Services.Portal;

public sealed class PortalMineralsAdminService : IPortalMineralsAdminService
{
    private readonly IMineralsService _minerals;

    public PortalMineralsAdminService(IMineralsService minerals) => _minerals = minerals;

    public Task<PagedEntityResponseDto<Mineral>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default) =>
        _minerals.GetPagedMineralsAsync(page, pageSize);

    public async Task<MineralsResponseDto?> GetForEditAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _minerals.GetMineralTree(id);
        return response.Result;
    }

    public async Task<int> SaveAsync(PortalMineralEditModel model, CancellationToken cancellationToken = default)
    {
        if (model.Id <= 0)
        {
            model.Approved = true;
            model.Visible = true;
            if (model.MineralsImage is null)
                throw new InvalidOperationException("Mineral image is required.");

            var dto = new MineralsDto
            {
                Name = model.Name,
                NameEn = model.NameEn,
                Description = model.Description,
                DescriptionEn = model.DescriptionEn,
                GeologicalDescriptionAr = model.GeologicalDescriptionAr,
                GeologicalDescriptionEn = model.GeologicalDescriptionEn,
                LocationDescriptionAr = model.LocationDescriptionAr,
                LocationDescriptionEn = model.LocationDescriptionEn,
                MapReference = model.MapReference,
                ReferenceSource = model.ReferenceSource,
                VerifiedBy = model.VerifiedBy,
                LastReviewed = model.LastReviewed,
                Approved = model.Approved,
                Visible = model.Visible,
                Status = model.Status,
                DisplayOrder = model.DisplayOrder,
                MineralsImage = BrowserFormFile.FromBrowser(model.MineralsImage)!,
                Properties = model.Properties.Select(p => new MineralsProprtyDto
                {
                    Title = p.Title,
                    TitleEn = p.TitleEn,
                    Description = p.Description,
                    DescriptionEn = p.DescriptionEn
                }).ToList(),
                Industries = model.Industries.Select(i => new MineralsIndustriesDto
                {
                    Title = i.Title,
                    TitleEn = i.TitleEn,
                    IndustryImage = BrowserFormFile.FromBrowser(i.IndustryImage)
                }).ToList(),
                Locations = model.Locations.Select(ToLocationDto).ToList(),
                OreGrades = model.OreGrades.Select(ToOreGradeDto).ToList()
            };

            var created = await _minerals.AddMineralsAsync(dto);
            return created.Id;
        }

        var update = new MineralsUpdateDto
        {
            Id = model.Id,
            Name = model.Name,
            NameEn = model.NameEn,
            Description = model.Description,
            DescriptionEn = model.DescriptionEn,
            GeologicalDescriptionAr = model.GeologicalDescriptionAr,
            GeologicalDescriptionEn = model.GeologicalDescriptionEn,
            LocationDescriptionAr = model.LocationDescriptionAr,
            LocationDescriptionEn = model.LocationDescriptionEn,
            MapReference = model.MapReference,
            ReferenceSource = model.ReferenceSource,
            VerifiedBy = model.VerifiedBy,
            LastReviewed = model.LastReviewed,
            Approved = model.Approved,
            Visible = model.Visible,
            Status = model.Status,
            DisplayOrder = model.DisplayOrder,
            MineralsImagePath = model.MineralsImagePath,
            MineralsImage = BrowserFormFile.FromBrowser(model.MineralsImage),
            Properties = model.Properties.Select(p => new MineralsProprtyDto
            {
                Id = p.Id,
                Title = p.Title,
                TitleEn = p.TitleEn,
                Description = p.Description,
                DescriptionEn = p.DescriptionEn
            }).ToList(),
            Industries = model.Industries.Select(i => new MineralsIndustriesDto
            {
                Id = i.Id,
                Title = i.Title,
                TitleEn = i.TitleEn,
                IndustryImagePath = i.IndustryImagePath,
                IndustryImage = BrowserFormFile.FromBrowser(i.IndustryImage)
            }).ToList(),
            Locations = model.Locations.Select(ToLocationDto).ToList(),
            OreGrades = model.OreGrades.Select(ToOreGradeDto).ToList()
        };

        await _minerals.UpdateMineralsAsync(update);
        return model.Id;
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        _minerals.DeleteMineralsAsync(id);

    private static MineralLocationDto ToLocationDto(PortalMineralLocationModel model) => new()
    {
        Id = model.Id,
        LocationDescriptionAr = model.LocationDescriptionAr,
        LocationDescriptionEn = model.LocationDescriptionEn,
        GisReference = model.GisReference,
        MapLayer = model.MapLayer,
        Governorate = model.Governorate,
        Region = model.Region,
        Latitude = model.Latitude,
        Longitude = model.Longitude,
        GeoJson = model.GeoJson,
        ReferenceSource = model.ReferenceSource,
        VerifiedBy = model.VerifiedBy,
        LastReviewed = model.LastReviewed,
        Approved = model.Approved,
        Visible = model.Visible,
        DisplayOrder = model.DisplayOrder
    };

    private static MineralOreGradeDto ToOreGradeDto(PortalMineralOreGradeModel model) => new()
    {
        Id = model.Id,
        OreGrade = model.OreGrade,
        Unit = model.Unit,
        Source = model.Source,
        VerifiedDate = model.VerifiedDate,
        Approved = model.Approved,
        Visible = model.Visible,
        DisplayOrder = model.DisplayOrder
    };
}
