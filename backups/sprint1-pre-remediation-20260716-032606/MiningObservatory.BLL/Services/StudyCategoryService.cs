using AutoMapper;
using MiningObservatory.BLL.DTOs.Study;
using MiningObservatory.BLL.Enums;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Exceptions;
using MiningObservatory.DAL.Interfaces;


namespace MiningObservatory.BLL.Services
{
    public class StudyCategoryService : IStudyCategoryService
    {
        public StudyCategoryService(IStudyCategoryRepository studyCategoryRepository, IMapper mapper, IStudyRepository studyRepository, ISaveFileService saveFileService)
        {
            _studyCategoryRepository = studyCategoryRepository;
            _mapper = mapper;
            _studyRepository = studyRepository;
            _saveFileService = saveFileService;
        }

        public IStudyCategoryRepository _studyCategoryRepository { get; }
        public IMapper _mapper { get; }
        public IStudyRepository _studyRepository { get; }
        public ISaveFileService _saveFileService { get; }

        public async Task<StudyCategory> CreateAsync(StudyCategory entity)
        {

            return await _studyCategoryRepository.AddAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {

            var count = await _studyRepository.StudyByCategoryCount(id);
            if (count > 0)
            {
                throw new BadRequestException("يجب حذف جميع الدراسات المدرجة ضمن هذه الفئة قبل حذفها.");
            }
            var entityToBeDeleted = await _studyCategoryRepository.GetByIdAsync(id);
            if (entityToBeDeleted is null)
            {
                throw new NotFoundException(nameof(entityToBeDeleted), id);
            }

            await _studyCategoryRepository.DeleteAsync(entityToBeDeleted);
        }

        public async Task<IEnumerable<StudyCategory>> ReadAllAsync()
        {
            return await _studyCategoryRepository.ListAllAsync();
        }

        public async Task<StudyCategory> ReadAsync(int id)
        {
            return await _studyCategoryRepository.GetByIdAsync(id);
        }

        public async Task UpdateAsync(StudyCategoryUpdateDto categoryUpdateDto)
        {

            string imgePath = string.Empty;
            var entityTobUpdated=await _studyCategoryRepository.GetByIdAsync(categoryUpdateDto.id);
            if (entityTobUpdated is null) 
            {
                throw new BadRequestException($"لا يوجد فئة دراسه برقم {categoryUpdateDto.id}");
            }
            if (categoryUpdateDto.Image is not null)
            {
                entityTobUpdated.Image = _saveFileService.SaveFile(categoryUpdateDto.Image, UploadFolder.study);
            }
            entityTobUpdated.Name = categoryUpdateDto.Name;
            entityTobUpdated.NameEn = categoryUpdateDto.NameEn;
            entityTobUpdated.DescriptionEn = categoryUpdateDto.DescriptionEn;
            await _studyCategoryRepository.UpdateAsync(entityTobUpdated);
        }

        public Task UpdateAsync(StudyCategory entity)
        {
            throw new NotImplementedException();
        }
    }
}
