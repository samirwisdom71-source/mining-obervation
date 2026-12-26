using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.DTOs.MiningAreaMap.update
{
    public class UpdateMiningAreaMapDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;
        public string TitleEn { get; set; } = string.Empty;

        public string SubTitle { get; set; } = string.Empty;
        public string SubTitleEn { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;
        public IFormFile? Image { get; set; }

        public string Description { get; set; }
        public string DescriptionEn { get; set; }
    }
}
