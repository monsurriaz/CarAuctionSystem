using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNet.Identity;

namespace CarAuctionSystem.Models
{
    public class Car
    {
        public int CarId { get; set; }

        public string Brand { get; set; }
        public string Model { get; set; }
        public string Specifications { get; set; }

        public decimal BasePrice { get; set; }
        public string ImagePath { get; set; }

        public bool IsApproved { get; set; }

        public string OwnerId { get; set; }
        public virtual ApplicationUser Owner { get; set; }

        // Navigation property
        public virtual Auction Auction { get; set; }
    }
}
