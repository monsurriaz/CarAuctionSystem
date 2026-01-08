using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarAuctionSystem.Models
{
    public class Auction
    {
        // PK = also FK to Car
        [Key, ForeignKey("Car")]
        public int CarId { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsClosed { get; set; }

        public virtual Car Car { get; set; }
        public virtual ICollection<Bid> Bids { get; set; }
    }
}
