using System.ComponentModel.DataAnnotations;

namespace EmployeeRegistration.Models
{
    public class Employee
    {
        [Range(1, 9999, ErrorMessage = "Id must be between 1 and 9999.")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 50 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required.")]
        public string Department { get; set; } = string.Empty;

        [Range(0, 40, ErrorMessage = "Experience must be between 0 and 40 years.")]
        public int Experience { get; set; }

        [Range(15000, 500000, ErrorMessage = "Salary must be between 15000 and 500000.")]
        public decimal Salary { get; set; }
    }
}
