using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.DTOs.Company
{
    public class CreateCompanyProfileRequest
    {
        public string CompanyName { get; set; }
        public string? CompanyDescription { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public IFormFile CompanyLogo { get; set; }
    }
}
