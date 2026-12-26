
namespace MiningObservatory.BLL.DTOs.Company
{
    public class CompanyProfileDto
    {
        public int Id { get; set; }
        public string CompanyName { get; set; }
        public string CompanyNameEn { get; set; }
        public string CompanyDescription { get; set; }
        public string CompanyDescriptionEn { get; set; }
        public string NoProject { get; set; }
        public string NoProduct { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public int Views { get; set; }
        public string CompanyId { get; set; }
        public bool IsApproved { get; set; }
        public string ProfileImage { get; set; }
        public string ProjectProducDescription { get; set; }

        public string ProjectProducDescriptionEn { get; set; }
        public List<CompanyProductDTO> Products { get; set; }
        //List of images 
        public List<string> CompanyProjects { get; set; }
    } 
    
    
    
    public class CompanyProfileDtoUI
    {
        public int Id { get; set; }
        public string CompanyName { get; set; }
        public string CompanyDescription { get; set; }
        public string NoProject { get; set; }
        public string NoProduct { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public int Views { get; set; }
        public string CompanyId { get; set; }
        public bool IsApproved { get; set; }
        public string ProfileImage { get; set; }
        public string ProjectProducDescription { get; set; }
        public string? WebsiteUrl { get; set; }
        public string? ContactEmail { get; set; }
        public string? ContactPhone { get; set; }
        public string? Industry { get; set; }
        public string? Activity { get; set; }
        public string? LicenseInfo { get; set; }
        public List<CompanyProductDTOUI> Products { get; set; }
        public List<string> CompanyProjects { get; set; }
    }
}
