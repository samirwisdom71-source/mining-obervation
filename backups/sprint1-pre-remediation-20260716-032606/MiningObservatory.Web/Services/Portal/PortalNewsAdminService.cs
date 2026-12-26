using MiningObservatory.BLL.DTOs.News;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Models;
using MiningObservatory.Web.Areas.Portal.Models.Cms;
using MiningObservatory.Web.Infrastructure;

namespace MiningObservatory.Web.Services.Portal;

public sealed class PortalNewsAdminService : IPortalNewsAdminService
{
    private readonly INewsService _news;

    public PortalNewsAdminService(INewsService news) => _news = news;

    public Task<PagedEntityResponseDto<News>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default) =>
        _news.GetPagedNewsAsync(page, pageSize);

    public Task<NewResponseDto> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _news.GetById(id);

    public async Task<PortalNewsEditModel> LoadEditModelAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await _news.GetById(id);
        return new PortalNewsEditModel
        {
            Id = item.Id,
            Title = item.Title,
            TitleEn = item.TitleEn,
            Summary = item.Summary,
            SummaryEn = item.SummaryEn,
            Content = item.Content,
            ContentEn = item.ContentEn,
            Author = item.Author,
            PublishedDate = item.PublishedDate,
            ImageUrl = item.ImageUrl,
            CoverImagePath = item.CoverImagePath,
            IsPublished = item.IsPublished
        };
    }

    public async Task<int> SaveAsync(PortalNewsEditModel model, CancellationToken cancellationToken = default)
    {
        if (model.Id <= 0)
        {
            if (model.Image is null)
                throw new InvalidOperationException("News image is required.");

            var created = await _news.AddNewsAsync(new AddNewsDto
            {
                Title = model.Title,
                TitleEn = model.TitleEn,
                Summary = model.Summary,
                SummaryEn = model.SummaryEn,
                Content = model.Content,
                ContentEn = model.ContentEn,
                Author = model.Author,
                PublishedDate = model.PublishedDate,
                File = BrowserFormFile.FromBrowser(model.Image)!,
                CoverImage = BrowserFormFile.FromBrowser(model.CoverImage)
            });
            return created.Id;
        }

        await _news.UpdateNewsAsync(new UpdateNewsDto
        {
            Id = model.Id,
            Title = model.Title,
            TitleEn = model.TitleEn,
            Summary = model.Summary,
            SummaryEn = model.SummaryEn,
            Content = model.Content,
            ContentEn = model.ContentEn,
            Author = model.Author,
            PublishedDate = model.PublishedDate,
            ImageUrl = model.ImageUrl,
            Image = BrowserFormFile.FromBrowser(model.Image),
            CoverImagePath = model.CoverImagePath,
            CoverImage = BrowserFormFile.FromBrowser(model.CoverImage),
            IsPublished = model.IsPublished
        });
        return model.Id;
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        _news.DeleteNewsAsync(id);

    public Task TogglePublishAsync(int id, bool published, CancellationToken cancellationToken = default) =>
        _news.ToggleNewsVisibilityAsync(id, published);
}
