using MiningObservatory.DAL.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Entities
{
    public class Category: AuditableEntity
    {
        public Category()
        {
            NewsItems = new List<News>();
        }
        public string Name { get; set; }             // Name of the category
        public string Description { get; set; }      // Brief description of the category
        public string Slug { get; set; }             // URL-friendly identifier (e.g., "technology", "sports")

        public bool IsActive { get; set; }           // Indicates if the category is active or inactive
        public int DisplayOrder { get; set; }        // Determines the order of display for the category
        // Navigation property
        public List<News> NewsItems { get; set; } // List of news articles in this category
       
    }
}
