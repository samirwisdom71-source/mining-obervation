using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Models
{
    public class PagedEntityResponseDto<T> where T : class
    {
       public  IEnumerable<T> data { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int NoRecords { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }
    }
}
