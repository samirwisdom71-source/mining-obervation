using AutoMapper;
using Microsoft.AspNetCore.Http;
using MiningObservatory.BLL.DTOs.News;
using MiningObservatory.BLL.Enums;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.BLL.Validators.News;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Exceptions;
using MiningObservatory.DAL.Interfaces;
using MiningObservatory.DAL.Models;


namespace MiningObservatory.BLL.Services
{
    public class NewsService : INewsService
    {
        public NewsService(INewsRepository newsRepository, ISaveFileService saveFileService, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _newsRepository = newsRepository;
            _saveFileService = saveFileService;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }

        public INewsRepository _newsRepository { get; }
        public ISaveFileService _saveFileService { get; }
        public IMapper _mapper { get; }
        public IHttpContextAccessor _httpContextAccessor { get; }

        public async Task<News> AddNewsAsync(AddNewsDto news)
        {
            var validator = new NewDTOValidator();
            var validationResult = await validator.ValidateAsync(news);
            if (validationResult.Errors.Count > 0)
            {
                throw new ValidationCustomException(validationResult);
            }
            string CoverPathImage = string.Empty;
            var fileUrl = _saveFileService.SaveFile(news.File, UploadFolder.news);
            if (news.CoverImage is not null)
            {
                CoverPathImage = _saveFileService.SaveFile(news.CoverImage, Enums.UploadFolder.news);
            }
            var entityTobeAdded = _mapper.Map<News>(news);
            entityTobeAdded.ImageUrl = fileUrl;
            entityTobeAdded.CoverImagePath = CoverPathImage;
            return await _newsRepository.AddAsync(entityTobeAdded);
        }

        public async Task DeleteNewsAsync(int id)
        {
            var newToBeDeleted = await _newsRepository.GetByIdAsync(id);
            if (newToBeDeleted is null)
            {
                throw new NotFoundException(nameof(newToBeDeleted), id);
            }
            await _newsRepository.DeleteAsync(newToBeDeleted);
        }

        public Task<IEnumerable<News>> GetAllNewsAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<NewResponseDto> GetById(int id)
        {
            return _mapper.Map<NewResponseDto>(await _newsRepository.GetByIdAsync(id));
        }

        public async Task<NewResponseDtoUI> GetByIdForLang(int id)
        {
            var lang = _httpContextAccessor.HttpContext?.Request.Headers["Accept-Language"].ToString();
            var newEntity = await _newsRepository.GetByIdAsync(id);
            var toBeReturned = new NewResponseDtoUI()
            {
                Id = id,
                Title = lang == "ar" ? newEntity.Title : newEntity.TitleEn,
                Summary = lang == "ar" ? newEntity.Summary : newEntity.SummaryEn,
                Content = lang == "ar" ? newEntity.Content : newEntity.ContentEn,
                Author = newEntity.Author,
                PublishedDate = newEntity.PublishedDate,
                ImageUrl = newEntity.ImageUrl,
                CoverImagePath = newEntity.CoverImagePath,
            };


            return toBeReturned;
        }

        public async Task<IEnumerable<NewResponseDtoUI>> GetLatestNewsAsync()
        {
            var lang = _httpContextAccessor.HttpContext?.Request.Headers["Accept-Language"].ToString();
            var news = await _newsRepository.GetLatestNewsAsync();
            var newTobeReturned = news.Select(newEntity => new NewResponseDtoUI
            {
                Id = newEntity.Id,
                Title = lang == "ar" ? newEntity.Title : newEntity.TitleEn,
                Summary = lang == "ar" ? newEntity.Summary : newEntity.SummaryEn,
                Content = lang == "ar" ? newEntity.Content : newEntity.ContentEn,
                Author = newEntity.Author,
                PublishedDate = newEntity.PublishedDate,
                ImageUrl = newEntity.ImageUrl,
                CoverImagePath = newEntity.CoverImagePath
            });

            return newTobeReturned;



        }

        public async Task<PagedEntityResponseDto<News>> GetPagedNewsAsync(int pageNumber, int pageSize)
        {

            var res = await _newsRepository.GetPagedReponseAsync(pageNumber, pageSize);
            return res;
        }
        public async Task<PagedEntityResponseDto<NewsUiDto>> GetPagedApprovedNewsAsync(int pageNumber, int pageSize)
        {
            var lang = _httpContextAccessor.HttpContext?.Request.Headers["Accept-Language"].ToString();

            var res = await _newsRepository.GetApprovedNewsAsync(pageNumber, pageSize);

            var tobeReturned = new PagedEntityResponseDto<NewsUiDto>();
            tobeReturned.NoRecords = res.NoRecords;
            tobeReturned.TotalRecords = res.TotalRecords;
            tobeReturned.TotalPages = res.TotalPages;
            tobeReturned.PageSize = pageSize;
            tobeReturned.data = res.data.Select(x => new NewsUiDto()
            {
                Id = x.Id,
                Title = lang == "ar" ? x.Title : x.TitleEn,
                Content = lang == "ar" ? x.Content : x.ContentEn,
                Summary = lang == "ar" ? x.Summary : x.SummaryEn,
                Author = x.Author,
                PublishedDate = x.PublishedDate,
                CoverImagePath = x.CoverImagePath,
                ImageUrl = x.ImageUrl,



            }).ToList();
            return tobeReturned;
        }
        public Task<IEnumerable<News>> SearchNewsAsync(string keyword)
        {
            throw new NotImplementedException();
        }

        public async Task ToggleNewsVisibilityAsync(int id, bool status)
        {
            await _newsRepository.ToggleNewsVisibilityAsync(id, status);
        }

        public async Task UpdateNewsAsync(UpdateNewsDto news)
        {
            string filePath = "";
            string CoverPathImage = string.Empty;
            var validator = new UpdateDTOValidator();
            var validationResult = await validator.ValidateAsync(news);
            if (validationResult.Errors.Count > 0)
            {
                throw new ValidationCustomException(validationResult);
            }
            var entityTobeUpdated = await _newsRepository.GetByIdAsync(news.Id);
            if (entityTobeUpdated is null)
            {

                throw new NotFoundException(nameof(entityTobeUpdated), news.Id);

            }

            if (news.Image is not null)
            {
                filePath = _saveFileService.SaveFile(news.Image, UploadFolder.news);
            }
            else
            {
                filePath = news.ImageUrl;
            }

            if (news.CoverImage is not null)
            {
                CoverPathImage = _saveFileService.SaveFile(news.CoverImage, Enums.UploadFolder.news);
            }
            entityTobeUpdated.ImageUrl = filePath;
            entityTobeUpdated.Content = news.Content;
            entityTobeUpdated.ContentEn = news.ContentEn;
            entityTobeUpdated.Title = news.Title;
            entityTobeUpdated.TitleEn = news.TitleEn;
            entityTobeUpdated.Author = news.Author;
            entityTobeUpdated.Summary = news.Summary;
            entityTobeUpdated.SummaryEn = news.SummaryEn;
            entityTobeUpdated.CoverImagePath = string.IsNullOrEmpty(CoverPathImage) ? news.CoverImagePath : CoverPathImage;
            await _newsRepository.UpdateAsync(entityTobeUpdated);
        }



    }
}
