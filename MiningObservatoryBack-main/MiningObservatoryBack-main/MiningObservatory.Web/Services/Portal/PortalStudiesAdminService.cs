using AutoMapper;
using MiningObservatory.BLL.DTOs.Study;
using MiningObservatory.BLL.Enums;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Interfaces;
using MiningObservatory.DAL.Models;
using MiningObservatory.Web.Areas.Portal.Models.Cms;
using MiningObservatory.Web.Infrastructure;

namespace MiningObservatory.Web.Services.Portal;

public sealed class PortalStudiesAdminService : IPortalStudiesAdminService
{
    private readonly IStudyService _studies;
    private readonly IStudyCategoryService _categories;
    private readonly IStudyAttachmentRepository _attachments;
    private readonly ISaveFileService _files;
    private readonly IMapper _mapper;
    private readonly MiningObservatory.BLL.Interfaces.ICacheService _cache;

    public PortalStudiesAdminService(
        IStudyService studies,
        IStudyCategoryService categories,
        IStudyAttachmentRepository attachments,
        ISaveFileService files,
        IMapper mapper,
        MiningObservatory.BLL.Interfaces.ICacheService cache)
    {
        _studies = studies;
        _categories = categories;
        _attachments = attachments;
        _files = files;
        _mapper = mapper;
        _cache = cache;
    }

    public async Task<PagedEntityResponseDto<StudyResponseDTO>> GetPagedStudiesAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var paged = await _studies.GetPagedStudiesAsync(page, pageSize);
        return new PagedEntityResponseDto<StudyResponseDTO>
        {
            data = _mapper.Map<List<StudyResponseDTO>>(paged.data),
            Page = paged.Page,
            PageSize = paged.PageSize,
            TotalPages = paged.TotalPages,
            TotalRecords = paged.TotalRecords,
            NoRecords = paged.NoRecords
        };
    }

    public async Task<StudyResponseDTO> GetStudyDetailsAsync(int id, CancellationToken cancellationToken = default) =>
        _mapper.Map<StudyResponseDTO>(await _studies.ReadAsync(id));

    public async Task<PortalStudyEditModel> LoadStudyEditModelAsync(int id, CancellationToken cancellationToken = default)
    {
        var study = await _studies.ReadAsync(id);
        return new PortalStudyEditModel
        {
            Id = study.Id,
            StudyName = study.StudyName,
            StudyNameEn = study.StudyNameEn,
            Body = study.Body,
            BodyEn = study.BodyEn,
            CategoryId = study.CategoryId,
            PublishDate = study.PublishDate,
            IsActive = study.IsActive,
            ImagePath = study.ImagePath,
            CoverImagePath = study.CoverImagePath,
            ExistingAttachments = (study.Attachments ?? []).Select(a => new PortalExistingAttachmentModel
            {
                Id = a.Id,
                FileName = a.FileName ?? "",
                FilePath = a.FilePath ?? "",
                Description = a.Description ?? "",
                ContentType = a.ContentType ?? "",
                FileSizeBytes = a.FileSizeBytes,
                PublicationStatus = a.PublicationStatus,
                Visible = a.Visible,
                RequiresPdfConversion = a.RequiresPdfConversion,
                PublishedPdfPath = a.PublishedPdfPath ?? ""
            }).ToList()
        };
    }

    public async Task<int> SaveStudyAsync(PortalStudyEditModel model, CancellationToken cancellationToken = default)
    {
        if (model.Id <= 0)
        {
            if (model.Image is null || model.CoverImage is null)
                throw new InvalidOperationException("Study image and cover are required.");

            var entity = new Study
            {
                StudyName = model.StudyName,
                StudyNameEn = model.StudyNameEn,
                Body = model.Body,
                BodyEn = model.BodyEn,
                CategoryId = model.CategoryId,
                PublishDate = model.PublishDate,
                IsActive = model.IsActive,
                ImagePath = await _files.SaveFileAsync(BrowserFormFile.FromBrowser(model.Image)!, UploadFolder.study, cancellationToken),
                CoverImagePath = await _files.SaveFileAsync(BrowserFormFile.FromBrowser(model.CoverImage)!, UploadFolder.study, cancellationToken),
                IsApproved = true,
                Attachments = []
            };

            foreach (var att in model.NewAttachments)
            {
                if (att.File is null)
                    continue;

                var path = await _files.SaveFileAsync(BrowserFormFile.FromBrowser(att.File)!, UploadFolder.studyFiles, cancellationToken);
                var requiresPdf = RequiresPdfConversion(att.File);
                entity.Attachments.Add(new StudyAttachment
                {
                    FileName = att.File.Name,
                    FilePath = path,
                    Description = att.Description,
                    ContentType = att.File.ContentType,
                    FileSizeBytes = (long)att.File.Size,
                    RequiresPdfConversion = requiresPdf,
                    PublicationStatus = requiresPdf
                        ? StudyAttachmentPublicationStatus.AwaitingPdf
                        : att.PublicationStatus,
                    Visible = att.Visible,
                    IsApproved = att.Visible && !requiresPdf
                });
            }

            var created = await _studies.CreateAsync(entity);
            PublicCacheBuster.BustBusinessIndex(_cache);
            return created.Id;
        }

        if (string.IsNullOrEmpty(model.ImagePath) && model.Image is null)
            throw new InvalidOperationException("Study image is required.");
        if (string.IsNullOrEmpty(model.CoverImagePath) && model.CoverImage is null)
            throw new InvalidOperationException("Study cover image is required.");

        var study = await _studies.ReadAsync(model.Id);

        study.StudyName = model.StudyName;
        study.StudyNameEn = model.StudyNameEn;
        study.Body = model.Body;
        study.BodyEn = model.BodyEn;
        study.CategoryId = model.CategoryId;
        study.PublishDate = model.PublishDate;
        study.IsActive = model.IsActive;

        if (string.IsNullOrEmpty(model.ImagePath) && model.Image is not null)
            study.ImagePath = await _files.SaveFileAsync(BrowserFormFile.FromBrowser(model.Image)!, UploadFolder.study, cancellationToken);

        if (string.IsNullOrEmpty(model.CoverImagePath) && model.CoverImage is not null)
            study.CoverImagePath = await _files.SaveFileAsync(BrowserFormFile.FromBrowser(model.CoverImage)!, UploadFolder.study, cancellationToken);

        foreach (var existing in model.ExistingAttachments)
        {
            var attachment = study.Attachments.FirstOrDefault(a => a.Id == existing.Id);
            if (attachment is not null)
            {
                attachment.Description = existing.Description;
                attachment.PublicationStatus = existing.PublicationStatus;
                attachment.Visible = existing.Visible;
                attachment.RequiresPdfConversion = existing.RequiresPdfConversion;
                attachment.PublishedPdfPath = existing.PublishedPdfPath;
                attachment.IsApproved = existing.Visible
                    && existing.PublicationStatus == StudyAttachmentPublicationStatus.Published;
            }
        }

        if (model.DeletedAttachmentIds.Count > 0)
            await _attachments.RemoveRangeAttatchments(model.DeletedAttachmentIds);

        foreach (var att in model.NewAttachments)
        {
            if (att.File is null)
                continue;

            var path = _files.SaveFile(BrowserFormFile.FromBrowser(att.File)!, UploadFolder.studyFiles);
            var requiresPdf = RequiresPdfConversion(att.File);
            study.Attachments.Add(new StudyAttachment
            {
                FileName = att.File.Name,
                FilePath = path,
                Description = att.Description,
                ContentType = att.File.ContentType,
                FileSizeBytes = (long)att.File.Size,
                RequiresPdfConversion = requiresPdf,
                PublicationStatus = requiresPdf
                    ? StudyAttachmentPublicationStatus.AwaitingPdf
                    : att.PublicationStatus,
                Visible = att.Visible,
                IsApproved = att.Visible && !requiresPdf
            });
        }

        await _studies.UpdateAsync(study);
        PublicCacheBuster.BustBusinessIndex(_cache);
        return model.Id;
    }

    public Task DeleteStudyAsync(int id, CancellationToken cancellationToken = default) =>
        _studies.DeleteAsync(id);

    public async Task ToggleVisibilityAsync(int id, bool published, CancellationToken cancellationToken = default)
    {
        await _studies.ToggleStudyVisibilityAsync(id, published);
        PublicCacheBuster.BustBusinessIndex(_cache);
    }

    public async Task<IEnumerable<StudyCategory>> GetCategoriesAsync(CancellationToken cancellationToken = default) =>
        await _categories.ReadAllAsync();

    public Task<StudyCategory> GetCategoryAsync(int id, CancellationToken cancellationToken = default) =>
        _categories.ReadAsync(id);

    public async Task<int> SaveCategoryAsync(PortalCategoryEditModel model, CancellationToken cancellationToken = default)
    {
        if (model.Id <= 0)
        {
            if (model.Image is null)
                throw new InvalidOperationException("Category image is required.");

            var entity = new StudyCategory
            {
                Name = model.Name,
                NameEn = model.NameEn,
                Description = model.Description,
                DescriptionEn = model.DescriptionEn,
                Image = await _files.SaveFileAsync(BrowserFormFile.FromBrowser(model.Image)!, UploadFolder.study, cancellationToken)
            };
            var created = await _categories.CreateAsync(entity);
            return created.Id;
        }

        await _categories.UpdateAsync(new StudyCategoryUpdateDto
        {
            id = model.Id,
            Name = model.Name,
            NameEn = model.NameEn,
            Description = model.Description,
            DescriptionEn = model.DescriptionEn,
            Image = BrowserFormFile.FromBrowser(model.Image)
        });
        return model.Id;
    }

    public Task DeleteCategoryAsync(int id, CancellationToken cancellationToken = default) =>
        _categories.DeleteAsync(id);

    private static bool RequiresPdfConversion(Microsoft.AspNetCore.Components.Forms.IBrowserFile file) =>
        file.ContentType.Equals("application/vnd.ms-powerpoint", StringComparison.OrdinalIgnoreCase)
        || file.ContentType.Equals("application/vnd.openxmlformats-officedocument.presentationml.presentation", StringComparison.OrdinalIgnoreCase)
        || Path.GetExtension(file.Name).Equals(".ppt", StringComparison.OrdinalIgnoreCase)
        || Path.GetExtension(file.Name).Equals(".pptx", StringComparison.OrdinalIgnoreCase);
}
