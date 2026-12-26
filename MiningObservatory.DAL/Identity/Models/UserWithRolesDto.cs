using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.DTOs.Auth
{
    public class UserWithRolesDto
    {
        public string UserId { get; set; }
        public string Email { get; set; }
        public List<string> Roles { get; set; }
        public bool Status { get; set; }
        public bool IsApproved { get; set; }
        public string CompanyName { get; set; }
        public bool IsEmailConfirmed { get; set; }
        public DateTime? CreateAt { get; set; }
     }
}
