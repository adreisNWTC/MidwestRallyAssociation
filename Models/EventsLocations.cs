using MidwestRallyAssociation.Models.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MidwestRallyAssociation.Models
{
    public class EventsLocations
    {
        public List<RaceEvent> RaceEvents { get; set; }

        public List<RaceLocation> RaceLocations { get; set; } 
    }
}