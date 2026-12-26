using MiningObservatory.BLL.DTOs.Section;
using MiningObservatory.DAL.Models.Section;

namespace MiningObservatory.BLL.Interfaces
{
    public interface ISectionService
    {
        public Task<SectionDataDto> GetSectionDataAsync(string staticIdentifier);
        public Task CreateSectionDataAsync(string StaticSectionId, CreateSectionDTO createSectionDTO);
        public Task AddNumberSection(string StaticSectionId,NumberSectionDto numberSectionDto);
        public Task CreateSectionDataWitLabelChartDataAsync(string StaticSectionId, CreateSectionWithLabelBarCharDTO createSectionDTO);
        public Task<SectionNumberResponseDto> GetNumberSection(string staticIdentifier);
        public Task<SectionNumberResponseUI> GetNumberSectionUI(string staticIdentifier);

        public Task DeleteSectionNumber(int number);
        public Task<CreateSectionDTOUI> GetSectionDataForLanAsync(string staticIdentifier);
        Task<CreateSectionDTOUI> GetSectionCardsForLanAsync(string staticIdentifier);
    }
}
