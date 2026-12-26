using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Models.Section
{
    public class CreateSectionDTO
    {

        public string Title { get; set; }
        public string TitleEn { get; set; }
        public string Description { get; set; }
        public string DescriptionEn { get; set; }
        public List<CardDto> Cards { get; set; }
        public List<GraphDto> Graph { get; set; }
    } 


    public class CreateSectionWithLabelBarCharDTO
    {
        public string? Title { get; set; }
        public string? TitleEn { get; set; }
        public string Description { get; set; }
        public string DescriptionEn { get; set; }
        public List<CardDto> Cards { get; set; }
        public List<GraphLabelBarChartDto> Graph { get; set; }
    }
}
