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
        /// <summary>Optional category code for permit/KPI grouping (admin-managed).</summary>
        public string? CategoryCode { get; set; }
        public string? Purpose { get; set; }
        public string? PurposeEn { get; set; }
        /// <summary>Reporting year when set (e.g. 2026). Null means year not declared — do not invent.</summary>
        public int? ReportingYear { get; set; }
        public int DisplayOrder { get; set; }
        /// <summary>When false, card is hidden on public UI but retained for admin.</summary>
        public bool IsActive { get; set; } = true;
        public int SectionId { get; set; }
        public Section Section { get; set; }
    }
}
