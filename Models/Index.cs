using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MidwestRallyAssociation.Models;
using MidwestRallyAssociation.Models.EntityFramework;

namespace MidwestRallyAssociation.Models
{
    public class Index
    {
        // Index model holds a list of every driver, vehicle, race event, and event result
        // available in their respective tables in the database
        public IEnumerable<Driver> Drivers;

        public IEnumerable<Vehicle> Vehicles;

        public IEnumerable<RaceEvent> RaceEvents;

        public IEnumerable<EventResult> EventResults;
    }
}