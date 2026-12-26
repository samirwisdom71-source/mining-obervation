using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Localization;
using MiningObservatory.BLL.DTOs.MiningAreaMap;
using MiningObservatory.BLL.DTOs.MiningAreaMap.create;
using MiningObservatory.BLL.DTOs.MiningAreaMap.update;
using MiningObservatory.BLL.Enums;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.BLL.Validators.Minerals;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Interfaces;
using MiningObservatory.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.Services
{
    public class MiningAreaMapService: IMiningAreaMapService
    {
        private readonly IMiningAreaMapRepository _repository;
        private readonly ISaveFileService _saveFileService;

        //private readonly IStringLocalizer<LocalizationResources> _localizer;

        public IMapper _mapper { get; }

        //IStringLocalizer<LocalizationResources> stringLocalizer,
        public MiningAreaMapService( IMapper mapper,IMiningAreaMapRepository repository, ISaveFileService saveFileService)
        {
            //_localizer = localizer;
            _mapper = mapper;
            _repository = repository;
            _saveFileService = saveFileService;
           
        }


        public async Task<MiningAreaMap?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<IReadOnlyList<MiningAreaMap>> GetAllAsync()
        {
            return await _repository.ListAllAsync();
        }

        public async Task<MiningAreaMap> CreateAsync(CreateMiningAreaMapDto dto)
        {

            var validators = new CreateMiningAreaMapDtoValidator();
            var validationResult = await validators.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                var errorMessages = validationResult.Errors.Select(e => e.ErrorMessage).ToList();

                // Option 1: throw exception directly (standard)
                throw new ValidationException(validationResult.Errors);

                // Option 2: custom throw (you can wrap in custom error object if needed)
                // throw new CustomValidationException(errorMessages);
            }
            // Save image
            var fileName = _saveFileService.SaveFile(dto.Image, UploadFolder.Maps);

            // Save record
            var entity = new MiningAreaMap
            {
                Title = dto.Title,
                TitleEn=dto.TitleEn,
                SubTitle=dto.SubTitle,
                SubTitleEn=dto.SubTitleEn,
                Description = dto.Description,
                DescriptionEn=dto.DescriptionEn,
                ImageUrl = $"{fileName}",
                CreatedAt = DateTime.UtcNow
            };

            return await _repository.AddAsync(entity);
        }
        public async Task UpdateAsync(UpdateMiningAreaMapDto dto)
        {
            // تحقق هل المستخدم رفع صورة جديدة
            if (dto.Image != null)
            {
                // 1- احفظ الصورة الجديدة
                var fileName = _saveFileService.SaveFile(dto.Image, UploadFolder.Maps);

                // 2- حدث المسار الجديد للصورة
                dto.ImageUrl = $"{fileName}";
            }

            // 3- بعد تحديث المسار أو بقاءه كما هو، قم بعمل التحديث
            await _repository.UpdateAsync(_mapper.Map<MiningAreaMap>(dto));
        }


        public async Task DeleteAsync(MiningAreaMap miningAreaMap)
        {
            await _repository.DeleteAsync(miningAreaMap);
        }

        public async Task<PagedEntityResponseDto<MiningAreaMap>> GetPagedResponseAsync(int page, int size)
        {
            var entityList= await _repository.GetPagedReponseAsync(page, size);
            return entityList;

        }

     
    }


}
