using CarAuctionSystem.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace CarAuctionSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Dashboard()
        {
            var vm = new AdminDashboardViewModel
            {
                // Pending cars (approval needed)
                PendingCars = db.Cars
                    .Where(c => !c.IsApproved)
                    .ToList(),

                // Running auctions (approved + live)
                RunningAuctions = db.Auctions
                    .Include("Car")
                    .Include("Bids")
                    .Where(a => !a.IsClosed)
                    .ToList()
            };

            return View(vm);
        }

        // GET
        public ActionResult ApproveCar(int id)
        {
            var car = db.Cars.Find(id);
            if (car == null) return HttpNotFound();

            return View(car);
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ApproveCar(int carId, int durationValue, string durationUnit)
        {
            var car = db.Cars.Find(carId);
            if (car == null) return HttpNotFound();

            car.IsApproved = true;

            DateTime endTime = DateTime.Now;

            if (durationUnit == "Minutes")
                endTime = DateTime.Now.AddMinutes(durationValue);
            else if (durationUnit == "Hours")
                endTime = DateTime.Now.AddHours(durationValue);
            else
                endTime = DateTime.Now.AddDays(durationValue);

            var auction = new Auction
            {
                CarId = car.CarId,
                StartTime = DateTime.Now,
                EndTime = endTime,
                IsClosed = false
            };

            db.Auctions.Add(auction);
            db.SaveChanges();

            return RedirectToAction("Dashboard");
        }
    }
}
