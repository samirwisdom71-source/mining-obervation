using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.DTOs.Company
{
    public class CompanyProductRequest
    {
        public string Title { get; set; }
        public IFormFile ProjectImage { get; set; }
    }    
    
    public class CompanyProductUpdateRequest
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string TitleEn { get; set; }
        public IFormFile? ProjectImage { get; set; }
        public string? ImagePath { get; set; }
    }
}
