using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.DTOs.Section
{
    public class SectionNumberResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; }  // Title of the section
        public string TitleEn { get; set; }  // Title of the section
        public string StaticIdentifier { get; set; }
        public string Description { get; set; }  // Description for the section
        public string DescriptionEn { get; set; }  // Description for the section
        public List<NumberSectionCardDTO> SectionNumbers { get; set; } = new List<NumberSectionCardDTO>();

    }



    public class SectionNumberResponseUI
    {
        public int Id { get; set; }
        public string Title { get; set; }  
        public string StaticIdentifier { get; set; }
        public string Description { get; set; }  // Description for the section
        public List<NumberSectionCardDTOUI> SectionNumbers { get; set; } = new List<NumberSectionCardDTOUI>();

    }
}
