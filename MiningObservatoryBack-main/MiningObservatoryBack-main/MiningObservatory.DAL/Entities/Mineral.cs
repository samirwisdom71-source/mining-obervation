using MiningObservatory.DAL.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Entities
{
    public class Mineral:AuditableEntity
    {
        public string Name { get; set; }
        public string? NameEn { get; set; }
        public string Description { get; set; }
        public string? DescriptionEn { get; set; }
        public string MineralsImage { get; set; }
        public string? ThumbnailImage { get; set; }
        public string? GeologicalDescriptionAr { get; set; }
        public string? GeologicalDescriptionEn { get; set; }
        public string? LocationDescriptionAr { get; set; }
        public string? LocationDescriptionEn { get; set; }
        public string? MapReference { get; set; }
        public string? ReferenceSource { get; set; }
        public string? VerifiedBy { get; set; }
        public DateTime? LastReviewed { get; set; }
        public bool Approved { get; set; }
        public bool Visible { get; set; } = true;
        public string? Status { get; set; }
        public int DisplayOrder { get; set; }
        public List<MineralsProprty> Properties { get; set; }
        public List<MineralsIndustries> Industries { get; set; }
        public List<MineralImage> Images { get; set; } = new();
        public List<MineralLocation> Locations { get; set; } = new();
        public List<MineralOreGrade> OreGrades { get; set; } = new();
    }
}
