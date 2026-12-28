using Microsoft.AspNetCore.Mvc;
using VehicleManagement.Models;

namespace VehicleManagement.Controllers
{
    public class VehicleController : Controller
    {
        private readonly List<Vehicle> _vehicles = new List<Vehicle>
        {
            new Vehicle { Id = 101, Brand = "Yamaha", ModelName = "R15", ManufacturingYear = 2026, Price = 190000 },
            new Vehicle { Id = 102, Brand = "Royal Enfield", ModelName = "Classic 350", ManufacturingYear = 2025, Price = 210000 },
            new Vehicle { Id = 103, Brand = "TVS", ModelName = "Apache RR310", ManufacturingYear = 2026, Price = 275000 },
            new Vehicle { Id = 104, Brand = "Honda", ModelName = "CB350", ManufacturingYear = 2025, Price = 215000 },
            new Vehicle { Id = 105, Brand = "Suzuki", ModelName = "Gixxer", ManufacturingYear = 2026, Price = 140000 }
        };

        // Action 1: Display all vehicles in a strongly typed view
        public IActionResult Index()
        {
            return View(_vehicles);
        }

        // Action 2: Display only vehicles priced above ₹200,000 using LINQ
        public IActionResult PremiumVehicles()
        {
            var filteredVehicles = _vehicles
                .Where(v => v.Price > 200000)
                .ToList();

            return View(filteredVehicles);
        }
    }
}
