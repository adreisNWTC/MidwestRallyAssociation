using MidwestRallyAssociation.Models.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MidwestRallyAssociation.Models
{
    public class EventsLocations
    {
        // EventsLocations holds a list of every race event and race location
        // available from their respective tables in the database
        public IEnumerable<RaceEvent> RaceEvents { get; set; }

        public IEnumerable<RaceLocation> RaceLocations { get; set; } 
    }
}