using MidwestRallyAssociation.Models;
using MidwestRallyAssociation.Models.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MidwestRallyAssociation.Controllers
{
    public class RaceResultsController : Controller
    {
        // Database connection
        private MRADatabaseEntities db = new MRADatabaseEntities();

        // GET: RaceResults
        public ActionResult Index()
        {
            // Create new Results Model object
            Results results = new Results();

            // Gather Drivers, RaceEvents, and EventResults data sets from database to assign
            // to the new Results model object. EventResults is ordered by FinishingPosition twice.
            // First is to grab all racers who DNF'd first, then place the rest of the racers on top of them
            results.Drivers = db.Drivers.ToList();
            results.RaceEvents = db.RaceEvents.OrderByDescending(re => re.Event_Date).ToList();
            results.EventResults = db.EventResults.OrderBy(er => er.FinishingPosition == 0)
                                                                    .ThenBy(er => er.FinishingPosition).ToList();

            // Return the new Results model to the RaceResults view
            return View("/Views/RaceResults/RaceResults.cshtml", results);
        }
    }
}