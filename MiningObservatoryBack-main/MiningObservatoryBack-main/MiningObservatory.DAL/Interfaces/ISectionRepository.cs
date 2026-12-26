using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Models.Section;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Interfaces
{
    public interface ISectionRepository: IAsyncRepository<Section>
    {
        public Task<SectionDataDto> GetSectionDataAsync(string staticIdentifier);
        public Task<Section> GetSectionByIdAsync(string staticIdentifier);
        public Task<Section> GetNumberSection(string staticIdentifier);
        //public Task<Section> GetNumberSectionUIForLand(string staticIdentifier,string lang);
        public Task<CreateSectionDTOUI> GetSectionDataForLanAsync(string staticIdentifier, string lang);
        Task<CreateSectionDTOUI> GetSectionCardsForLanAsync(string staticIdentifier, string lang);
    }
}
