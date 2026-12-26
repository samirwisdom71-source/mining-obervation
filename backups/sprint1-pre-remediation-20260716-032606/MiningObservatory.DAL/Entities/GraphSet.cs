using MiningObservatory.DAL.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Entities
{
    public class GraphSet: AuditableEntity
    {
        public string Name { get; set; }
        public string? NameEn { get; set; }
        public List<string> Data { get; set; }
        public Graph? Graph { get; set; }
    }
}
