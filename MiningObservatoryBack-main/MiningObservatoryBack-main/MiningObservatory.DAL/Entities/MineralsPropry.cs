using MiningObservatory.DAL.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Entities
{
    public class MineralsProprty : AuditableEntity
    {
        public string Title { get; set; }
        public string? TitleEn { get; set; }
        public string Description { get; set; }
        public string? DescriptionEn { get; set; }
    }
}
