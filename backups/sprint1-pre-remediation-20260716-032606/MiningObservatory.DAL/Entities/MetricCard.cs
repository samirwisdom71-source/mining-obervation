using MiningObservatory.DAL.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace MiningObservatory.DAL.Entities
{
    public class MetricCard: AuditableEntity
    {

        public string MainTitle { get; set; }  
        public string? MainTitleEn { get; set; }  
        public double Value { get; set; }   
        public string Subtitle { get; set; }   
        public string SubtitleEn { get; set; }   
        public int SectionId { get; set; }
        public Section Section { get; set; }
    }
}
