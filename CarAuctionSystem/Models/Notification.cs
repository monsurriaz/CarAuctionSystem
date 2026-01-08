using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CarAuctionSystem.Models
{
    public class Notification
    {
        public int NotificationId { get; set; }
        public string Message { get; set; }
        public bool IsRead { get; set; }

        public string UserId { get; set; }
        public virtual ApplicationUser User { get; set; }

        public DateTime CreatedAt { get; set; }
    }

}