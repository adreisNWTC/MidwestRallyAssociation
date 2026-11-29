using MidwestRallyAssociation.Models;
using MidwestRallyAssociation.Models.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace MidwestRallyAssociation.Controllers
{
    public class DriversController : Controller
    {
        // Database connection
        private MRADatabaseEntities db = new MRADatabaseEntities();

        // GET: Drivers
        public ActionResult Index(int? teamSelected, string vehicleMakeSelected)
        {
            // Index parameters are taken as input from the filtering drop down fields
            // int? allows for null values to be passed from the drop down fields. This normally
            // happens when the user clicks filter when the default field values are entered

            // Both filters should work together. If they don't, something is broken

            // Create a new DriverVehicle model object
            DriverVehicle driverVehicles = new DriverVehicle();

            // Assign the Drivers and Vehicles database table data to the model
            driverVehicles.Drivers = db.Drivers.ToList();
            driverVehicles.Vehicles = db.Vehicles.ToList();

            // Create new select list items for the Team filtering field on the Driver's page.
            // Item content is pulled from the Teams table from the database, assigning
            // each select list item an ID value and a text content value for each racing team
            driverVehicles.AllTeams = db.Teams.Select(t => new SelectListItem()
            {
                Text = t.Team_Name,
                Value = t.Team_ID.ToString()
            }).ToList();

            // Create new select list items for the Vehicle Make filtering field on the Driver's page.
            // Each list item's content is pulled from the Vehicles table from the database, assigning
            // each select list item an ID value and a text content value for each vehicle
            // make, model, and year. Distinct() is used to remove duplicate Make entires from the list
            driverVehicles.AllVehicleMakes = db.Vehicles.Select(vm => new SelectListItem() 
            {
                Text = vm.Vehicle_Make,
                Value = vm.Vehicle_Make
            }).Distinct().ToList();

            // Create a new list of Drivers from the database
            List<Driver> drivers = db.Drivers.ToList();

            // Validates the value passed from the drop down fields is valid
            // Displays drivers based on the selected team from drop down 
            if (teamSelected.HasValue)
            {
                drivers = drivers.Where(d => d.Team_ID == teamSelected).ToList();
            }

            // Validates the user selection from the drop down field
            // Adds drivers to the displayed driver list based on the selected vehicle make from drop down
            if (!String.IsNullOrEmpty(vehicleMakeSelected))
            {
                drivers = drivers.Where
                    (d => d.Vehicles.Any(v => v.Vehicle_Make == vehicleMakeSelected)).ToList();
            }

            // Assign the created and updated drivers list to the created DriverVehicles object
            driverVehicles.Drivers = drivers;

            // Return the new model object to the Drivers view
            return View("/Views/Drivers/Drivers.cshtml", driverVehicles);
        }
    }
}