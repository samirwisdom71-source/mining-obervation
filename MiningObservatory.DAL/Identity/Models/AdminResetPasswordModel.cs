using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Identity.Models
{
    public class AdminResetPasswordModel
    {
        public string AccountId { get; set; }
        public string Password { get; set; }
    }
}
