using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Models
{
    public class AlgoliaConfigCustom
    {
        public string AppId { get; set; }
        public string SearchAPIKey { get; set; }
        public string WriteAPIKey { get; set; }
        public string Index { get; set; }

    }
}
