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
        public List<Driver> Drivers;

        public List<Vehicle> Vehicles;

        public List<Team> Teams;

        public List<RaceEvent> RaceEvents;

        public List<EventResult> EventResults;

        public decimal Winnings;
    }
}