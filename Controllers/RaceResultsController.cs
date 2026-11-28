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
            Results results = new Results();

            List<EventResult> eventResults = db.EventResults.OrderBy(er => er.FinishingPosition == 0)
                                                                                     .ThenBy(er => er.FinishingPosition).ToList();

            List<RaceEvent> raceEvents = db.RaceEvents.ToList();
            List<Driver> drivers = db.Drivers.ToList();

            results.Drivers = drivers;
            results.RaceEvents = raceEvents;
            results.EventResults = eventResults;

            return View("/Views/RaceResults/RaceResults.cshtml", results);
        }
    }
}