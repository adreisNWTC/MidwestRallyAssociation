using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MidwestRallyAssociation.Models;
using MidwestRallyAssociation.Models.EntityFramework;

namespace MidwestRallyAssociation.Models
{
    public class DriverVehicle
    {
        public string TeamSelected { get; set; }

        public string VehicleMakeSelected { get; set; }

        public IEnumerable<SelectListItem> AllTeams { get; set; }

        public IEnumerable<SelectListItem> AllVehicleMakes { get; set; }

        public IEnumerable<Driver> Drivers { get; set; }

        public IEnumerable<Team> Teams { get; set; }

        public IEnumerable<Vehicle> Vehicles { get; set; }
    }
}