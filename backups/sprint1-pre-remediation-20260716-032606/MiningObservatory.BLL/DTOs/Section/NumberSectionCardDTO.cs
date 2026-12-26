using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.DTOs.Section
{
    public class NumberSectionCardDTO
    {
        public int Id { get; set; }
        public int? Number { get; set; } = 0;
        public string StatisticsSummary { get; set; }
        public string Title { get; set; }
        public string TitleEn { get; set; }
        public string Icon { get; set; }
    } 
    public class NumberSectionCardDTOUI
    {
        public int Id { get; set; }
        public int? Number { get; set; }= 0;
        public string StatisticsSummary { get; set; }
        public string Title { get; set; }
        public string Icon { get; set; }
    }
}
