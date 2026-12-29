using EmployeeApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private static readonly List<Employee> _employees = new()
        {
            new Employee { Id = 1, Name = "Aarav Sharma", Department = "Engineering", Email = "aarav@company.com", Salary = 75000 },
            new Employee { Id = 2, Name = "Priya Nair", Department = "HR", Email = "priya@company.com", Salary = 62000 },
            new Employee { Id = 3, Name = "Rohan Verma", Department = "Finance", Email = "rohan@company.com", Salary = 68000 },
            new Employee { Id = 4, Name = "Muskan Srivastav", Department = "IT", Email= "muskan@company.com", Salary = 90000}
        };
        [HttpGet]
        public ActionResult<IEnumerable<Employee>> GetAll()
        {
            return Ok(_employees);
        }

        [HttpGet("{id}")]
        public ActionResult<Employee> GetById(int id)
        {
            var employee = _employees.FirstOrDefault(e => e.Id == id);
            if (employee is null)
            {
                return NotFound($"Employee with Id {id} not found.");
            }

            return Ok(employee);
        }

        [HttpPost]
        public ActionResult<Employee> Create([FromBody] Employee newEmployee)
        {
            newEmployee.Id = _employees.Count == 0 ? 1 : _employees.Max(e => e.Id) + 1;
            _employees.Add(newEmployee);

            return CreatedAtAction(nameof(GetById), new { id = newEmployee.Id }, newEmployee);
        }
    }
}
