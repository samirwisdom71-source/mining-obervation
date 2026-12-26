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

    public PortalCompaniesAdminService(ICompanyProfileService companies, ICompanyProfileRepository repository)
    {
        _companies = companies;
        _repository = repository;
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
            CompanyNameEn = dto?.CompanyNameEn ?? profile.CompanyName ?? "",
            CompanyDescription = profile.CompanyDescription ?? "",
            CompanyDescriptionEn = profile.CompanyDescriptionEn ?? "",
            NoProject = profile.NoProject ?? "",
            NoProduct = profile.NoProduct ?? "",
            ProjectProducDescription = profile.ProjectProducDescription ?? "",
            ProjectProducDescriptionEn = profile.ProjectProducDescriptionEn ?? "",
            ProfileImage = profile.ProfileImage,
            Latitude = profile.Latitude,
            Longitude = profile.Longitude,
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
    }

    public Task ToggleVisibilityAsync(string companyAccountId, bool published, CancellationToken cancellationToken = default) =>
        _companies.ToggleCompanyVisibility(companyAccountId, published);

    public Task DeleteAsync(int profileId, CancellationToken cancellationToken = default) =>
        _companies.DeleteCompanyProfileAsync(profileId);
}
