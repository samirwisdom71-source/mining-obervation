using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.DTOs.Company
{
    public class UpdateCompanyProfileRequest
    {
        public int Id { get; set; }
        public string? CompanyName { get; set; }
        public string CompanyDescription { get; set; }
        public IFormFile? CompanyLogo { get; set; }
        public string NoProject { get; set; }
        public string NoProduct { get; set; }
        public string? ProfileImage { get; set; }
        public string ProjectProducDescription { get; set; }
        public List<CompanyProductRequest> Products { get; set; }
        //List of images 
        public List<IFormFile> CompanyProjects { get; set; }
        public string? CompanyId { get; set; }
    }
    
    public class SuperUpdateCompanyProfileRequest
    {
        public int Id { get; set; }
        public string? CompanyName { get; set; }
        public string? CompanyNameEn { get; set; }
        public string CompanyDescription { get; set; }
        public string CompanyDescriptionEn { get; set; }
        public IFormFile? CompanyLogo { get; set; }
        public string NoProject { get; set; }
        public string NoProduct { get; set; }
        public List<string>? ProjectPathes { get; set; }
        public string? ProfileImage { get; set; }
        public double? Latitude { get; set; } = 0;
        public double? Longitude { get; set; } = 0;
        public int? LayerType { get; set; }
        public string ProjectProducDescription { get; set; }
        public string ProjectProducDescriptionEn { get; set; }
        public string? WebsiteUrl { get; set; }
        public string? ContactEmail { get; set; }
        public string? ContactPhone { get; set; }
        public string? IndustryAr { get; set; }
        public string? IndustryEn { get; set; }
        public string? ActivityAr { get; set; }
        public string? ActivityEn { get; set; }
        public string? LicenseInfoAr { get; set; }
        public string? LicenseInfoEn { get; set; }
        public int DisplayOrder { get; set; }
        public List<CompanyProductUpdateRequest> Products { get; set; }
        //List of images 
        public List<IFormFile>? CompanyProjects { get; set; }
        public string? CompanyId { get; set; }
    }
}
