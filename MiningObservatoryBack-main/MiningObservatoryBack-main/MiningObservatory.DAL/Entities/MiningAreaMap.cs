using MiningObservatory.DAL.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Entities
{
    public class MiningAreaMap: AuditableEntity
    {

        public string Title { get; set; } = string.Empty;
        public string TitleEn { get; set; } = string.Empty;
        public string SubTitle { get; set; } = string.Empty;
        public string SubTitleEn { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string Description { get; set; }
        public string DescriptionEn { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
