using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.DTOs.News
{
    public class UpdateNewsDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string TitleEn { get; set; }
        public string Content { get; set; }
        public string ContentEn { get; set; }
        public string Author { get; set; }
        public DateTime PublishedDate { get; set; }
        public string Summary { get; set; }
        public string SummaryEn { get; set; }
        public string? ImageUrl { get; set; }
        public IFormFile? Image { get; set; }

        public IFormFile? CoverImage{ get; set; }
        public string? CoverImagePath { get; set; }
        public bool IsPublished { get; set; } = false;
        public int ViewCount { get; set; } = 0;
    }
}
