using CarAuctionSystem.Models;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CarAuctionSystem.Controllers
{
    [Authorize]
    public class SellerController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Dashboard()
        {
            var userId = User.Identity.GetUserId();
            var cars = db.Cars
                .Where(c => c.OwnerId == userId)
                .ToList();

            return View(cars);
        }

        public ActionResult CreateCar()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateCar(Car car)
        {
            if (!ModelState.IsValid)
                return View(car);

            car.OwnerId = User.Identity.GetUserId();
            car.IsApproved = false;

            db.Cars.Add(car);
            db.SaveChanges();

            return RedirectToAction("Dashboard");
        }
    }
}