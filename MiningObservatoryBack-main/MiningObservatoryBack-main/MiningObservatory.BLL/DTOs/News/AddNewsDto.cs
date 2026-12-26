using Microsoft.AspNetCore.Http;
namespace MiningObservatory.BLL.DTOs.News
{
    public class AddNewsDto
    {
        public string Title { get; set; }
        public string TitleEn { get; set; }
        public string Content { get; set; }
        public string ContentEn { get; set; }
        public string Author { get; set; }
        public DateTime PublishedDate { get; set; }= DateTime.Now;
        public string Summary { get; set; }
        public string SummaryEn { get; set; }
        public IFormFile File { get; set; }
        public IFormFile? CoverImage { get; set; }
      
    } 
    
    
    public class NewsUiDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Author { get; set; }
        public DateTime PublishedDate { get; set; }= DateTime.Now;
        public string Summary { get; set; }
        public string ImageUrl { get; set; }
        public string CoverImagePath { get; set; }

    }
}
