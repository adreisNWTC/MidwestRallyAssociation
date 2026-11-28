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
            DriverVehicle driverVehicles = new DriverVehicle();

            driverVehicles.Drivers = db.Drivers.ToList();
            driverVehicles.Vehicles = db.Vehicles.ToList();

            driverVehicles.AllTeams = db.Teams.Select(t => new SelectListItem()
            {
                Text = t.Team_Name,
                Value = t.Team_ID.ToString()
            }).ToList();

            driverVehicles.AllVehicleMakes = db.Vehicles.Select(vm => new SelectListItem() 
            {
                Text = vm.Vehicle_Make,
                Value = vm.Vehicle_Make
            }).Distinct().ToList();

            List<Driver> drivers = db.Drivers.ToList();

            if (teamSelected.HasValue)
            {
                drivers = drivers.Where(d => d.Team_ID == teamSelected).ToList();
            }

            if (!String.IsNullOrEmpty(vehicleMakeSelected))
            {
                drivers = drivers.Where
                    (d => d.Vehicles.Any(v => v.Vehicle_Make == vehicleMakeSelected)).ToList();
            }

            driverVehicles.Drivers = drivers;

            return View("/Views/Drivers/Drivers.cshtml", driverVehicles);
        }
    }
}