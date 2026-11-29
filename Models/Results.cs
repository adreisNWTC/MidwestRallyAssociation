using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MidwestRallyAssociation.Models;
using MidwestRallyAssociation.Models.EntityFramework;

namespace MidwestRallyAssociation.Models
{
    public class Results
    {
        // Results holds a list of every driver, race event, and event result available
        // in their respective tables in the database
        public IEnumerable<Driver> Drivers { get; set; }

        public IEnumerable<RaceEvent> RaceEvents { get; set; }

        public IEnumerable<EventResult> EventResults { get; set; }
    }
}