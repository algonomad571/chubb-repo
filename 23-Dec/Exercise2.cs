using System;
using System.Collections.Generic;

namespace CollectionsExercises
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Designation { get; set; }

        public Employee(int id, string name, string designation)
        {
            Id = id;
            Name = name;
            Designation = designation;
        }

        public override string ToString()
        {
            return $"ID: {Id} | Name: {Name} | Designation: {Designation}";
        }
    }

    public class DepartmentManager
    {
        private Dictionary<string, List<Employee>> departments =
            new Dictionary<string, List<Employee>>(StringComparer.OrdinalIgnoreCase);

        public void AddDepartment(string departmentName)
        {
            if (string.IsNullOrWhiteSpace(departmentName))
            {
                Console.WriteLine("Department name cannot be empty.");
                return;
            }

            if (departments.ContainsKey(departmentName))
            {
                Console.WriteLine($"Error: Department '{departmentName}' already exists. Duplicate not added.");
                return;
            }

            departments[departmentName] = new List<Employee>();
            Console.WriteLine($"Added department: {departmentName}");
        }

        public void AddEmployee(string departmentName, Employee employee)
        {
            if (employee == null)
            {
                Console.WriteLine("Cannot add a null employee.");
                return;
            }

            if (!departments.ContainsKey(departmentName))
            {
                Console.WriteLine($"Error: Department '{departmentName}' does not exist.");
                return;
            }

            if (FindEmployeeById(employee.Id, out string existingDept, out _))
            {
                Console.WriteLine($"Error: Employee ID {employee.Id} already exists in '{existingDept}'. Duplicate not added.");
                return;
            }

            departments[departmentName].Add(employee);
            Console.WriteLine($"Added {employee} to '{departmentName}'.");
        }

        public bool FindEmployeeById(int employeeId, out string departmentName, out Employee employee)
        {
            foreach (KeyValuePair<string, List<Employee>> entry in departments)
            {
                foreach (Employee emp in entry.Value)
                {
                    if (emp.Id == employeeId)
                    {
                        departmentName = entry.Key;
                        employee = emp;
                        return true;
                    }
                }
            }

            departmentName = null;
            employee = null;
            return false;
        }

        public void SearchEmployee(int employeeId)
        {
            if (FindEmployeeById(employeeId, out string deptName, out Employee emp))
            {
                Console.WriteLine($"Found in '{deptName}' -> {emp}");
            }
            else
            {
                Console.WriteLine($"Employee with ID {employeeId} not found across any department.");
            }
        }

        public void TransferEmployee(int employeeId, string sourceDept, string targetDept)
        {
            if (!departments.ContainsKey(sourceDept))
            {
                Console.WriteLine($"Cannot transfer: Source department '{sourceDept}' not found.");
                return;
            }

            if (!departments.ContainsKey(targetDept))
            {
                Console.WriteLine($"Cannot transfer: Target department '{targetDept}' not found.");
                return;
            }

            Employee empToTransfer = null;
            foreach (Employee emp in departments[sourceDept])
            {
                if (emp.Id == employeeId)
                {
                    empToTransfer = emp;
                    break;
                }
            }

            if (empToTransfer == null)
            {
                Console.WriteLine($"Cannot transfer: Employee ID {employeeId} not found in '{sourceDept}'.");
                return;
            }

            departments[sourceDept].Remove(empToTransfer);
            departments[targetDept].Add(empToTransfer);
            Console.WriteLine($"Transferred {empToTransfer.Name} (ID {employeeId}) from '{sourceDept}' to '{targetDept}'.");
        }

        public void DisplayDepartmentCounts()
        {
            Console.WriteLine("\n--- Employee Count by Department ---");
            if (departments.Count == 0)
            {
                Console.WriteLine("No departments available.");
                return;
            }

            foreach (KeyValuePair<string, List<Employee>> entry in departments)
            {
                Console.WriteLine($"{entry.Key}: {entry.Value.Count}");
            }
        }

        public void DisplayHighestHeadcountDepartment()
        {
            Console.WriteLine("\n--- Department with Highest Employee Count ---");
            if (departments.Count == 0)
            {
                Console.WriteLine("No departments available.");
                return;
            }

            string topDept = null;
            int maxCount = -1;
            bool isTie = false;

            foreach (KeyValuePair<string, List<Employee>> entry in departments)
            {
                int count = entry.Value.Count;
                if (count > maxCount)
                {
                    maxCount = count;
                    topDept = entry.Key;
                    isTie = false;
                }
                else if (count == maxCount)
                {
                    isTie = true;
                }
            }

            if (isTie)
            {
                Console.WriteLine($"Highest count is {maxCount} (tie detected; first matched: '{topDept}').");
            }
            else
            {
                Console.WriteLine($"{topDept} ({maxCount} employees)");
            }
        }

        public int CalculateTotalEmployees()
        {
            int total = 0;
            foreach (KeyValuePair<string, List<Employee>> entry in departments)
            {
                total += entry.Value.Count;
            }
            return total;
        }

        public void DisplayAllDepartments()
        {
            Console.WriteLine("\n--- All Departments & Employees ---");
            foreach (KeyValuePair<string, List<Employee>> entry in departments)
            {
                Console.WriteLine($"[{entry.Key}]");
                if (entry.Value.Count == 0)
                {
                    Console.WriteLine("  (No employees)");
                }
                else
                {
                    foreach (Employee emp in entry.Value)
                    {
                        Console.WriteLine($"  {emp}");
                    }
                }
            }
        }
    }

    class Program
    {
        static void Main()
        {
            DepartmentManager manager = new DepartmentManager();

            // Initialize departments
            manager.AddDepartment("IT");
            manager.AddDepartment("HR");
            manager.AddDepartment("Operations");

            // Initialize employees (synthesized IDs since the PDF only lists names)
            manager.AddEmployee("IT", new Employee(1, "Rahul", "Developer"));
            manager.AddEmployee("IT", new Employee(2, "Priya", "QA Engineer"));
            manager.AddEmployee("IT", new Employee(3, "Arjun", "DevOps Engineer"));

            manager.AddEmployee("HR", new Employee(4, "Sneha", "HR Manager"));
            manager.AddEmployee("HR", new Employee(5, "Kiran", "Recruiter"));

            manager.AddEmployee("Operations", new Employee(6, "Amit", "Operations Lead"));
            manager.AddEmployee("Operations", new Employee(7, "Neha", "Analyst"));

            Console.WriteLine("\n--- Testing Operations ---");

            // 1. Add a new department (unique + duplicate check)
            manager.AddDepartment("Finance");
            manager.AddDepartment("IT");

            // 2. Add an employee to an existing department (unique + duplicate ID + missing dept)
            manager.AddEmployee("Finance", new Employee(8, "Vikram", "Accountant"));
            manager.AddEmployee("IT", new Employee(1, "Duplicate Rahul", "Intern"));
            manager.AddEmployee("UnknownDept", new Employee(9, "Tara", "Analyst"));

            // 3. Search across all departments by ID
            manager.SearchEmployee(3);
            manager.SearchEmployee(999);

            // 4. Transfer an employee from IT to HR
            manager.TransferEmployee(2, "IT", "HR");
            manager.TransferEmployee(999, "IT", "HR");

            // 5. Display employee count of each department
            manager.DisplayDepartmentCounts();

            // 6. Identify department with highest employee count
            manager.DisplayHighestHeadcountDepartment();

            // 7. Total number of employees across all departments
            Console.WriteLine($"\nTotal Employees Across All Departments: {manager.CalculateTotalEmployees()}");

            // Final state
            manager.DisplayAllDepartments();
        }
    }
}