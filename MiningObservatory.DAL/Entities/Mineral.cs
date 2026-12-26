using MiningObservatory.DAL.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Entities
{
    public class Mineral:AuditableEntity
    {
        public string Name { get; set; }
        public string? NameEn { get; set; }
        public string Description { get; set; }
        public string? DescriptionEn { get; set; }
        public string MineralsImage { get; set; }
        public List<MineralsProprty> Properties { get; set; }
        public List<MineralsIndustries> Industries { get; set; }
    }
}
