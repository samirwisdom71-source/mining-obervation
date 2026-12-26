using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.DTOs.Company
{
    public class InvestmentOpportunitiesDto
    {
        public int? Id { get; set; }
        public string Title { get; set; }
        public string TitleEn { get; set; }
        public string ExtraDetails { get; set; }
        public string ExtraDetailsEn { get; set; }
        public IFormFile? Image { get; set; }
        public IFormFile? CoverImage { get; set; }
        public string? CoverImagePath { get; set; }
        public string? ImagePath { get; set; }
        public string Body { get; set; }
        public string BodyEn { get; set; }
  
        //public string TotalImports { get; set; }
        //public string TotalExports { get; set; }
    }
    
    public class InvestmentOpportunitiesResponseDto
    {
        public int? Id { get; set; }
        public string Title { get; set; }
        public string Image { get; set; }
        public bool IsApproved { get; set; }
        public string CoverImagePath { get; set; }
        public string Body { get; set; }
        public string ExtraDetails { get; set; }
        public string ExtraDetailsEn { get; set; }
        //public string TotalImports { get; set; }
        //public string TotalExports { get; set; }
    }
}
