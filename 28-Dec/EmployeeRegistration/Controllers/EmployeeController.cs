using Microsoft.AspNetCore.Mvc;
using EmployeeRegistration.Models;

namespace EmployeeRegistration.Controllers
{
    public class EmployeeController : Controller
    {
        // GET: /Employee/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Employee/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(Employee employee)
        {
            if (ModelState.IsValid)
            {
                return View("Details", employee);
            }

            return View(employee);
        }
    }
}
