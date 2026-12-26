using MiningObservatory.DAL.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Entities
{

    public class CompanyProfilePagedDto
    {
        public int Id { get; set; }
        public string CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string? NoProject { get; set; }
        public string? NoProduct { get; set; }
        public string? ProfileImage { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
    }

    /// <summary>Lightweight row for portal admin company list (no includes).</summary>
    public class CompanyProfileAdminListItem
    {
        public int Id { get; set; }
        public string CompanyId { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public bool IsApproved { get; set; }
    }
    public class CompanyProfile : AuditableEntity
    {
        public string CompanyName { get; set; }
        public string? CompanyDescription { get; set; }
        public string? CompanyDescriptionEn { get; set; }
        public string? NoProject { get; set; }
        public string? NoProduct { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public int? Views { get; set; } = 0;
        public string? ProfileImage { get; set; }
        public string? ProjectProducDescription { get; set; }
        public string? ProjectProducDescriptionEn { get; set; }
        public List<CompanyProduct> Products { get; set; }
        //List of images 
        public List<string>? CompanyProjects { get; set; }
        public ApplicationUser Company { get; set; }
        public string CompanyId { get; set; }
    }
}
