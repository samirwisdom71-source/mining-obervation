using AutoMapper;
using Microsoft.AspNetCore.Http;
using MiningObservatory.BLL.DTOs.Static;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.BLL.Response;
using MiningObservatory.BLL.Validators.Static;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Exceptions;
using MiningObservatory.DAL.Interfaces;
using MiningObservatory.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.Services
{
    public class StaticService : IStaticService
    {
        public StaticService(IStaticRepository staticRepository, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _staticRepository = staticRepository;
            
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }

        public IStaticRepository _staticRepository { get; }
        public IMapper _mapper { get; }
        public IHttpContextAccessor _httpContextAccessor { get; }

        public async Task<ApiResponse<PageHeader>> UpdatePageHeaderAsync(PageHeaderDto pageHeaderDto)
        {
            var validator = new PageHeaderValidator();
            var validationResult = await validator.ValidateAsync(pageHeaderDto);
            var errorMessages = new List<string>();
            if (validationResult.Errors.Count > 0)
            {
                foreach (var error in validationResult.Errors)
                {

                    errorMessages.Add(error.ErrorMessage);
                }

                return new ApiResponse<PageHeader>(new BadRequestException(string.Join("|", errorMessages)));
            }


            var pageHeaderTobUpdatedOrAdded = await _staticRepository.GetPageHeaderByStaticIdAsync(pageHeaderDto.PageIdentifier);
            if (pageHeaderTobUpdatedOrAdded is null)
            {
                pageHeaderTobUpdatedOrAdded = _mapper.Map<PageHeader>(pageHeaderDto);
                await _staticRepository.UpdatePageHeaderAsync(pageHeaderTobUpdatedOrAdded);
            }
            else
            {

            pageHeaderTobUpdatedOrAdded.Title = pageHeaderDto.Title;
            pageHeaderTobUpdatedOrAdded.TitleEn = pageHeaderDto.TitleEn;
            pageHeaderTobUpdatedOrAdded.ContentEn = pageHeaderDto.ContentEn;
            pageHeaderTobUpdatedOrAdded.Content = pageHeaderDto.Content;
            }



            await _staticRepository.UpdatePageHeaderAsync(pageHeaderTobUpdatedOrAdded);




            return new ApiResponse<PageHeader>();
        }


        public async Task<ApiResponse<PageHeader>> GetPageHeaderAsync(string pageId)
        {
           return new ApiResponse<PageHeader>(await _staticRepository.GetPageHeaderByStaticIdAsync(pageId));
            
        }  
        public async Task<ApiResponse<PageHeaderDTOUI>> GetPageHeaderUiAsync(string pageId)
        {
            var lang = _httpContextAccessor.HttpContext?.Request.Headers["Accept-Language"].ToString();
            return new ApiResponse<PageHeaderDTOUI>(await _staticRepository.GetPageHeaderByStaticIdForLangAsync(pageId,lang));
        }
    }
}
