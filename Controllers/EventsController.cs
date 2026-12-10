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
            // Create a new EventsLocations model object
            EventsLocations eventsLocations = new EventsLocations();

            // Assign the data sets of the RaceEvents and RaceLocations tables to the new model
            // The RaceEvents data set is ordered by the event date, and in a descending order
            eventsLocations.RaceEvents = db.RaceEvents.OrderByDescending(re => re.Event_Date).ToList();
            eventsLocations.RaceLocations = db.RaceLocations.ToList();

            // Return the model to the specific Events view
            return View("/Views/Events/Events.cshtml", eventsLocations);
        }
    }
}