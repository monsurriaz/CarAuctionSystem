using System.Collections.Generic;

namespace CarAuctionSystem.Models
{
    public class AdminDashboardViewModel
    {
        public List<Car> PendingCars { get; set; }
        public List<Auction> RunningAuctions { get; set; }
    }
}
