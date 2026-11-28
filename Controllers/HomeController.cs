using MidwestRallyAssociation.Models;
using MidwestRallyAssociation.Models.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MidwestRallyAssociation.Controllers
{
    public class HomeController : Controller
    {
        // Database connection
        private MRADatabaseEntities db = new MRADatabaseEntities();

        public ActionResult Index()
        {
            Index model = new Index();

            model.Drivers = db.Drivers.ToList();
            model.Vehicles = db.Vehicles.ToList();
            model.Teams = db.Teams.ToList();
            model.RaceEvents = db.RaceEvents.OrderByDescending(re => re.Event_Date).ToList();
            model.EventResults = db.EventResults.ToList();

            return View(model);
        }

        public ActionResult About()
        {
            ViewBag.Message = "About Us";

            return View();
        }

        public ActionResult Documentation()
        {
            return View();
        }
    }
}