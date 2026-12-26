using MiningObservatory.DAL.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Entities
{
    public class SectionNumber:AuditableEntity
    {
        public int Number { get; set; }  
        public string  StatisticsSummary { get; set; }  

        public string Title { get; set; } 
        public string? TitleEn { get; set; } 
        public string Icon { get; set; }
    }
}
