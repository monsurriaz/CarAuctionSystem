using CarAuctionSystem.Models;
using System;
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;

namespace CarAuctionSystem.Controllers
{
    public class AuctionController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Details(int id)
        {
            var auction = db.Auctions
                .Include(a => a.Car)
                .Include(a => a.Bids.Select(b => b.User))
                .FirstOrDefault(a => a.CarId == id);

            if (auction == null) return HttpNotFound();

            if (!auction.IsClosed && DateTime.Now >= auction.EndTime)
            {
                auction.IsClosed = true;
                db.SaveChanges();
            }

            return View(auction);
        }

    }
}
