using MiningObservatory.DAL.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Entities
{
    public class PageHeader: AuditableEntity
    {
        public string Title { get; set; }
        public string TitleEn { get; set; }
        public string Content { get; set; }
        public string ContentEn { get; set; }
        public string PageIdentifier { get; set; }
    }

    public class PageHeaderDTOUI
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string PageIdentifier { get; set; }
    }
}
