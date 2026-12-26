using MiningObservatory.DAL.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Entities
{
    public class News: AuditableEntity
    {
        public string Title { get; set; }       
        public string TitleEn { get; set; }       
        public string Content { get; set; }   
        public string ContentEn { get; set; }   
        public string Author { get; set; }         
        public DateTime PublishedDate { get; set; } 
        public string Summary { get; set; }       
        public string SummaryEn { get; set; }       
        public string ImageUrl { get; set; }             
        public string CoverImagePath { get; set; }             
        public bool IsPublished { get; set; }  
        public bool DisplayOnHomePage { get; set; }
        public int ViewCount { get; set; }
        public Category? category { get; set; }

    }
}
