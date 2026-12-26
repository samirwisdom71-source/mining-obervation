using MiningObservatory.BLL.DTOs.Company;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Exceptions;
using MiningObservatory.DAL.Interfaces;
using MiningObservatory.DAL.Models;


namespace MiningObservatory.BLL.Services
{

    public class InvestmentOpportunitiesService : IInvestmentOpportunitiesService
    {
        public InvestmentOpportunitiesService(IInvestmentOpportunitiesRepository investmentOpportunitiesRepository, ISaveFileService saveFileService)
        {
            _InvestmentOpportunitiesRepository = investmentOpportunitiesRepository;
            _saveFileService = saveFileService;
        }

        public IInvestmentOpportunitiesRepository _InvestmentOpportunitiesRepository { get; }
        public ISaveFileService _saveFileService { get; }

        public async Task<InvestmentOpportunitiesDto> AddInvestmentOpportunitiesAsync(InvestmentOpportunitiesDto investmentOpportunitiesDto)
        {
            var imagePath = _saveFileService.SaveFile(investmentOpportunitiesDto.Image, Enums.UploadFolder.investmentOpportunities);
            var imageCoverPath = _saveFileService.SaveFile(investmentOpportunitiesDto.CoverImage, Enums.UploadFolder.investmentOpportunities);


            var ToBeAdded = new InvestmentOpportunities()
            {
                Title = investmentOpportunitiesDto.Title,
                TitleEn = investmentOpportunitiesDto.TitleEn,

                ExtraDetails = investmentOpportunitiesDto.ExtraDetails,
                ExtraDetailsEn = investmentOpportunitiesDto.ExtraDetailsEn,
             
                body = investmentOpportunitiesDto.Body,
                bodyEn = investmentOpportunitiesDto.BodyEn,
                Image = imagePath,
                ImageCoverPath = imageCoverPath,
                TotalImports = string.IsNullOrWhiteSpace(investmentOpportunitiesDto.TotalImports) ? null : investmentOpportunitiesDto.TotalImports.Trim(),
                TotalExports = string.IsNullOrWhiteSpace(investmentOpportunitiesDto.TotalExports) ? null : investmentOpportunitiesDto.TotalExports.Trim()
            };

            var entity = await _InvestmentOpportunitiesRepository.AddAsync(ToBeAdded);
            investmentOpportunitiesDto.Id = entity.Id;
            return investmentOpportunitiesDto;

        }

        public async Task DeleteInvestmentOpportunitiesAsync(int id)
        {
            var entity = await _InvestmentOpportunitiesRepository.GetByIdAsync(id);
            if (entity is null)
            {
                throw new NotFoundException(nameof(entity), id);
            }
            await _InvestmentOpportunitiesRepository.DeleteAsync(entity);
        }

        public Task<IEnumerable<InvestmentOpportunitiesDto>> GetAllNewsAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<PagedEntityResponseDto<InvestmentOpportunities>> GetApprovedInvestmentOpportunities(int pageNumber, int pageSize)
        {
            return await _InvestmentOpportunitiesRepository.GetApprovedInvestmentOpportunities(pageNumber, pageSize);
        }

        public async Task<InvestmentOpportunities> GetById(int id)
        {
            return await _InvestmentOpportunitiesRepository.GetByIdAsync(id);
        }

        public async Task<PagedEntityResponseDto<InvestmentOpportunities>> GetPagedInvestmentOpportunitiesAsync(int pageNumber, int pageSize)
        {
            var res = await _InvestmentOpportunitiesRepository.GetPagedReponseAsync(pageNumber, pageSize);
            return res;
        }

        public async Task ToggleInvestmentOpportunitiesVisibilityAsync(int id, bool status)
        {
           await _InvestmentOpportunitiesRepository.ToggleInvestmentOpportunitiesVisibilityAsync(id, status);
        }

        public async Task UpdateInvestmentOpportunitiesAsync(InvestmentOpportunitiesDto investmentOpportunitiesDto, int Id)
        {

            string imagePath = string.Empty;
            string CoverPathImage = string.Empty;

            if (investmentOpportunitiesDto.Image is not null)
            {
                imagePath = _saveFileService.SaveFile(investmentOpportunitiesDto.Image, Enums.UploadFolder.investmentOpportunities);
            }

            if (investmentOpportunitiesDto.CoverImage is not null)
            {
                CoverPathImage = _saveFileService.SaveFile(investmentOpportunitiesDto.CoverImage, Enums.UploadFolder.investmentOpportunities);
            }
            var tobeUpdated = await _InvestmentOpportunitiesRepository.GetByIdAsync(Id);
            if (tobeUpdated is null)
            {
                throw new NotFoundException(nameof(tobeUpdated), Id);

            }
            tobeUpdated.Title = investmentOpportunitiesDto.Title;
            tobeUpdated.TitleEn = investmentOpportunitiesDto.TitleEn;

            tobeUpdated.ExtraDetailsEn = investmentOpportunitiesDto.ExtraDetailsEn;
            tobeUpdated.ExtraDetails= investmentOpportunitiesDto.ExtraDetails;



            

            tobeUpdated.body = investmentOpportunitiesDto.Body;
            tobeUpdated.bodyEn = investmentOpportunitiesDto.BodyEn;
            tobeUpdated.TotalExports = string.IsNullOrWhiteSpace(investmentOpportunitiesDto.TotalExports) ? null : investmentOpportunitiesDto.TotalExports.Trim();
            tobeUpdated.TotalImports = string.IsNullOrWhiteSpace(investmentOpportunitiesDto.TotalImports) ? null : investmentOpportunitiesDto.TotalImports.Trim();

            tobeUpdated.ImageCoverPath = string.IsNullOrEmpty(CoverPathImage) ? investmentOpportunitiesDto.CoverImagePath : CoverPathImage;
            tobeUpdated.Image = string.IsNullOrEmpty(imagePath) ? investmentOpportunitiesDto.ImagePath : imagePath;
            await _InvestmentOpportunitiesRepository.UpdateAsync(tobeUpdated);
        }
    }
}
