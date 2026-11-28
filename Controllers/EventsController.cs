using MidwestRallyAssociation.Models;
using MidwestRallyAssociation.Models.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MidwestRallyAssociation.Controllers
{
    public class EventsController : Controller
    {
        // Database connection
        private MRADatabaseEntities db = new MRADatabaseEntities();

        // GET: Events
        public ActionResult Index()
        {
            EventsLocations eventsLocations = new EventsLocations();

            eventsLocations.RaceEvents = db.RaceEvents.OrderByDescending(re => re.Event_Date).ToList();
            eventsLocations.RaceLocations = db.RaceLocations.ToList();

            return View("/Views/Events/Events.cshtml", eventsLocations);
        }
    }
}