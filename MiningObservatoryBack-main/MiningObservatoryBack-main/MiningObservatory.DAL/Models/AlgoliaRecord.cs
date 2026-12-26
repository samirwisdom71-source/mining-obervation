using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Models
{
    public class AlgoliaRecord
    {
        public string ObjectID { get; set; }
        public string Title { get; set; }
        public string TitleEn { get; set; }
        public string Content { get; set; }
        public string ContentEn { get; set; }
        public string Route { get; set; }
        public string TertiaryText { get; set; }
        public string TertiaryTextEn { get; set; }
        public string ImageURL { get; set; }
    }
}
