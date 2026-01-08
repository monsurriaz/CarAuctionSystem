using CarAuctionSystem.Models;
using Microsoft.AspNet.Identity;
using System;
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;

namespace CarAuctionSystem.Controllers
{
    [Authorize]
    public class BidController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        [HttpPost]
        public ActionResult PlaceBid(int auctionId, decimal amount)
        {
            var auction = db.Auctions
                .Include(a => a.Bids)
                .Include(a => a.Car)
                .FirstOrDefault(a => a.CarId == auctionId);

            if (auction == null || auction.IsClosed)
                return HttpNotFound();

            decimal highestBid = auction.Bids.Any()
                ? auction.Bids.Max(b => b.Amount)
                : auction.Car.BasePrice;

            if (amount <= highestBid)
            {
                TempData["Error"] = "Bid must be higher than current price.";
                return RedirectToAction("Details", "Auction", new { id = auctionId });
            }

            var bid = new Bid
            {
                Amount = amount,
                BidTime = DateTime.Now,
                AuctionId = auction.CarId,   // ✅ CORRECT
                UserId = User.Identity.GetUserId()
            };

            db.Bids.Add(bid);
            db.SaveChanges();

            return RedirectToAction("Details", "Auction", new { id = auctionId });
        }

    }
}
