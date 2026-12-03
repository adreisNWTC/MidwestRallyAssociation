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
            // Create a new Index model
            Index model = new Index();

            // Retrieves Drivers, Vehicles, RaceEvents, and EventResults datasets as a list to 
            // attach to the model. The RaceEvents data set is ordered by the event date,
            // in a descending order
            model.Drivers = db.Drivers.ToList();
            model.Vehicles = db.Vehicles.ToList();
            model.RaceEvents = db.RaceEvents.OrderByDescending(re => re.Event_Date).ToList();
            model.EventResults = db.EventResults.OrderBy(er => er.FinishingPosition == 0)
                                                                    .ThenBy(er => er.FinishingPosition).ToList();

            // Return the new Index model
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