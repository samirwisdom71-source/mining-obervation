using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public DateTime? DateJoined { get; set; }=DateTime.Now;
        public bool IsBanned { get; set; }=false;
        public bool IsDeleted { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public int LoginCount { get; set; }
        public string ProfileImageUrl { get; set; }
        public ICollection<UserNotification> UserNotifications { get; set; } = new List<UserNotification>();

    }

    public class ActivityStatsDto
    {
        public DateTime? LastLoginDate { get; set; }
        public int LoginCount { get; set; }
        public string ProfileImage { get; set; }
    }

}
