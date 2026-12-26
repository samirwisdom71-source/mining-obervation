using MiningObservatory.DAL.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Entities
{
    public class GraphDataPoint: AuditableEntity
    {
      
        public string Name { get; set; } 
        public string? NameEn { get; set; } 
        public string Value { get; set; }  // Value of the data point (e.g., "100", "200")

        public int GraphId { get; set; }  // Foreign key to the Graph
        public Graph Graph { get; set; }  // Navigation property to the Graph
    }
}
