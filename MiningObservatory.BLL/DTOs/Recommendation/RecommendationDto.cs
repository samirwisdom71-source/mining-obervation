using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.DTOs.Recommendation
{
    public class RecommendationDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Email { get; set; }
        public bool IsRead { get; set; }=false;
    }
}
