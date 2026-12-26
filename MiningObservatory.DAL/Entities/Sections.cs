using MiningObservatory.DAL.Common;
using MiningObservatory.DAL.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Entities
{
    public class Section: AuditableEntity
    {
        public string Title { get; set; }  // Title of the section
        public string? TitleEn { get; set; }  // Title of the section
        public string StaticIdentifier { get; set; }
        public string Description { get; set; }  // Description for the section
        public string? DescriptionEn { get; set; }  // Description for the section
        public ICollection<SectionNumber> SectionNumbers { get; set; } = new List<SectionNumber>();
        public ICollection<MetricCard> MetricCards { get; set; } = new List<MetricCard>();
        public ICollection<Graph> Graphs { get; set; } = new List<Graph>();
    }
}
