using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.DTOs.Static
{
    public class PageHeaderDto
    {
        public int Id { get; set; }
        public string Title { get; set; }   
        public string TitleEn { get; set; }   
        public string Content { get; set; }
        public string ContentEn { get; set; }
        public string PageIdentifier { get; set; }
    }
}
