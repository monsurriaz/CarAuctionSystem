using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarAuctionSystem.Models
{
    public class Bid
    {
        public int BidId { get; set; }

        public decimal Amount { get; set; }
        public DateTime BidTime { get; set; }

        public string UserId { get; set; }
        public virtual ApplicationUser User { get; set; }

        public int AuctionId { get; set; }   // FK to Auction

        [ForeignKey("AuctionId")]
        public virtual Auction Auction { get; set; }
    }
}
