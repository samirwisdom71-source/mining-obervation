using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Entities
{
    public class UserNotification
    {
        public int NotificationId { get; set; }
        public Notification Notification { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public bool IsRead { get; set; } = false;
    }
}
