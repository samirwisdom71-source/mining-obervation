using MiningObservatory.BLL.DTOs.Company;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Interfaces;
using MiningObservatory.DAL.Models;
using MiningObservatory.Web.Areas.Portal.Models.Cms;
using MiningObservatory.Web.Infrastructure;

namespace MiningObservatory.Web.Services.Portal;

public sealed class PortalCompaniesAdminService : IPortalCompaniesAdminService
{
    private readonly ICompanyProfileService _companies;
    private readonly ICompanyProfileRepository _repository;
    private readonly MiningObservatory.BLL.Interfaces.ICacheService _cache;

    public PortalCompaniesAdminService(
        ICompanyProfileService companies,
        ICompanyProfileRepository repository,
        MiningObservatory.BLL.Interfaces.ICacheService cache)
    {
        _companies = companies;
        _repository = repository;
        _cache = cache;
    }

    public Task<PagedEntityResponseDto<CompanyProfileAdminListItem>> GetPagedListAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default) =>
        _repository.GetPagedCompanyProfileListAsync(page, pageSize, search);

    public async Task<PortalCompanyEditModel> LoadEditModelAsync(int profileId, CancellationToken cancellationToken = default)
    {
        var profile = await _repository.GetCompanyProfileIdTreeAsync(profileId);
        var dto = (await _companies.GetCompanyProfileAsync(profileId)).Result;
        return new PortalCompanyEditModel
        {
            Id = profile.Id,
            CompanyId = profile.CompanyId,
            CompanyName = profile.CompanyName ?? "",
            CompanyNameEn = profile.CompanyNameEn ?? "",
            CompanyDescription = profile.CompanyDescription ?? "",
            CompanyDescriptionEn = profile.CompanyDescriptionEn ?? "",
            NoProject = profile.NoProject ?? "",
            NoProduct = profile.NoProduct ?? "",
            ProjectProducDescription = profile.ProjectProducDescription ?? "",
            ProjectProducDescriptionEn = profile.ProjectProducDescriptionEn ?? "",
            ProfileImage = profile.ProfileImage,
            Latitude = profile.Latitude,
            Longitude = profile.Longitude,
            LayerType = (int)profile.LayerType,
            WebsiteUrl = profile.WebsiteUrl,
            ContactEmail = profile.ContactEmail,
            ContactPhone = profile.ContactPhone,
            IndustryAr = profile.IndustryAr,
            IndustryEn = profile.IndustryEn,
            ActivityAr = profile.ActivityAr,
            ActivityEn = profile.ActivityEn,
            LicenseInfoAr = profile.LicenseInfoAr,
            LicenseInfoEn = profile.LicenseInfoEn,
            DisplayOrder = profile.DisplayOrder,
            ExistingProjectPaths = profile.CompanyProjects?.ToList() ?? [],
            Products = profile.Products?.Select(p => new PortalCompanyProductModel
            {
                Id = p.Id,
                Title = p.Title,
                TitleEn = p.TitleEn ?? "",
                ImagePath = p.ProjectImage
            }).ToList() ?? [],
            IsApproved = profile.IsApproved
        };
    }

    public async Task<PortalCompanyEditModel> LoadEditModelByAccountIdAsync(string accountId, CancellationToken cancellationToken = default)
    {
        var profile = await _repository.GetCompanyProfileByCompanyIdAsync(accountId);
        if (profile is null)
            return new PortalCompanyEditModel { CompanyId = accountId };

        return await LoadEditModelAsync(profile.Id, cancellationToken);
    }

    public async Task SaveAsync(PortalCompanyEditModel model, CancellationToken cancellationToken = default)
    {
        var request = new SuperUpdateCompanyProfileRequest
        {
            Id = model.Id,
            CompanyId = model.CompanyId,
            CompanyName = model.CompanyName,
            CompanyNameEn = model.CompanyNameEn,
            CompanyDescription = model.CompanyDescription,
            CompanyDescriptionEn = model.CompanyDescriptionEn,
            NoProject = model.NoProject,
            NoProduct = model.NoProduct,
            ProjectProducDescription = model.ProjectProducDescription,
            ProjectProducDescriptionEn = model.ProjectProducDescriptionEn,
            ProfileImage = model.ProfileImage,
            CompanyLogo = BrowserFormFile.FromBrowser(model.CompanyLogo),
            Latitude = model.Latitude,
            Longitude = model.Longitude,
            LayerType = model.LayerType,
            WebsiteUrl = model.WebsiteUrl,
            ContactEmail = model.ContactEmail,
            ContactPhone = model.ContactPhone,
            IndustryAr = model.IndustryAr,
            IndustryEn = model.IndustryEn,
            ActivityAr = model.ActivityAr,
            ActivityEn = model.ActivityEn,
            LicenseInfoAr = model.LicenseInfoAr,
            LicenseInfoEn = model.LicenseInfoEn,
            DisplayOrder = model.DisplayOrder,
            ProjectPathes = model.ExistingProjectPaths,
            CompanyProjects = model.NewProjectFiles.Select(f => BrowserFormFile.FromBrowser(f)!).ToList(),
            Products = model.Products.Select(p => new CompanyProductUpdateRequest
            {
                Id = p.Id,
                Title = p.Title,
                TitleEn = p.TitleEn,
                ImagePath = p.ImagePath,
                ProjectImage = BrowserFormFile.FromBrowser(p.ProjectImage)
            }).ToList()
        };

        await _companies.SuperUpdateCompanyProfileAsync(model.Id, request);

        var entity = await _repository.GetCompanyProfileIdTreeAsync(model.Id);
        if (entity is not null)
        {
            entity.LayerType = (MiningObservatory.DAL.Enum.FacilityLayerType)model.LayerType;
            await _repository.UpdateAsync(entity);
        }

        if (!string.IsNullOrWhiteSpace(model.CompanyId))
            await _companies.ToggleCompanyVisibility(model.CompanyId, true);

        PublicCacheBuster.BustBusinessIndex(_cache);
    }

    public async Task ToggleVisibilityAsync(string companyAccountId, bool published, CancellationToken cancellationToken = default)
    {
        await _companies.ToggleCompanyVisibility(companyAccountId, published);
        PublicCacheBuster.BustBusinessIndex(_cache);
    }

    public Task DeleteAsync(int profileId, CancellationToken cancellationToken = default) =>
        _companies.DeleteCompanyProfileAsync(profileId);
}
