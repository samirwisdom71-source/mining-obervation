using MiningObservatory.DAL.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Entities
{
    public class CompanyProduct: AuditableEntity
    {
        public string Title { get; set; }
        public string TitleEn { get; set; }
        public string ProjectImage { get; set; }
    }
}
