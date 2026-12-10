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
        // Holds the selected value from the Team filtering drop down field from the Drivers page
        public string TeamSelected { get; set; }

        // Holds the selected value from the Vehicle Make filtering drop down field from the Drivers page
        public string VehicleMakeSelected { get; set; }

        // These two lists hold each option available to the Teams and Vehicle make filtering drop down fields
        public IEnumerable<SelectListItem> AllTeams { get; set; }

        public IEnumerable<SelectListItem> AllVehicleMakes { get; set; }

        // Each hold a list of drivers, teams, and vehicles
        public IEnumerable<Driver> Drivers { get; set; }

        public IEnumerable<Team> Teams { get; set; }

        public IEnumerable<Vehicle> Vehicles { get; set; }
    }
}