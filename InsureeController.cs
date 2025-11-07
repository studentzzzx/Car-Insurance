using System;
using System.Linq;
using System.Web.Mvc;
using CarInsurance.Models;

namespace CarInsurance.Controllers
{
    public class InsureeController : Controller
    {
        private InsuranceEntities db = new InsuranceEntities();

        // GET: Insuree
        public ActionResult Index()
        {
            return View(db.Insurees.ToList());
        }

        // GET: Insuree/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Insuree/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,FirstName,LastName,EmailAddress,DateOfBirth,CarYear,CarMake,CarModel,SpeedingTickets,DUI,CoverageType")] Insuree insuree)
        {
            if (ModelState.IsValid)
            {
                decimal monthlyTotal = 50m;

                var today = DateTime.Today;
                var age = today.Year - insuree.DateOfBirth.Year;
                if (insuree.DateOfBirth.Date > today.AddYears(-age)) age--;

                if (age <= 18) monthlyTotal += 100m;
                else if (age >= 19 && age <= 25) monthlyTotal += 50m;
                else monthlyTotal += 25m;

                if (insuree.CarYear < 2000) monthlyTotal += 25m;
                else if (insuree.CarYear > 2015) monthlyTotal += 25m;

                if (insuree.CarMake?.ToLower() == "porsche")
                {
                    monthlyTotal += 25m;
                    if (insuree.CarModel?.ToLower() == "911 carrera")
                        monthlyTotal += 25m;
                }

                monthlyTotal += insuree.SpeedingTickets * 10m;

                if (insuree.DUI) monthlyTotal *= 1.25m;
                if (insuree.CoverageType) monthlyTotal *= 1.5m;

                insuree.Quote = Math.Round(monthlyTotal, 2);

                db.Insurees.Add(insuree);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(insuree);
        }

        // GET: Insuree/Admin
        public ActionResult Admin()
        {
            var insurees = db.Insurees.ToList();
            return View(insurees);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
