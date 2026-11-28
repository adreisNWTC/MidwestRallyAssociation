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
        public List<EventResult> EventResults { get; set; }

        public List<RaceEvent> RaceEvents { get; set; }

        public List<Driver> Drivers { get; set; }
    }
}