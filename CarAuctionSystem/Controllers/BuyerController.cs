using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CarAuctionSystem.Models;
using Microsoft.AspNet.Identity;
using System.Web.Mvc;

namespace CarAuctionSystem.Controllers
{
    [Authorize]
    public class BuyerController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Dashboard()
        {
            var userId = User.Identity.GetUserId();

            var auctions = db.Bids
                .Where(b => b.UserId == userId)
                .Select(b => b.Auction)
                .Distinct()
                .ToList();

            return View(auctions);
        }
    }
}