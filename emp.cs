using System;
using System.Collections.Generic;
using System.Linq;

namespace LINQEmployeeExample
{
    public class Employee
    {
        public int EmpID { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public double Salary { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>()
            {
                new Employee { EmpID = 1, Name = "John", Department = "HR", Salary = 45000 },
                new Employee { EmpID = 2, Name = "Sowmya", Department = "IT", Salary = 70000 },
                new Employee { EmpID = 3, Name = "Rohit", Department = "IT", Salary = 65000 },
                new Employee { EmpID = 4, Name = "Deeksha", Department = "Finance", Salary = 55000 },
                new Employee { EmpID = 5, Name = "Sreekanth", Department = "IT", Salary = 80000 }
            };

            Console.Write("Enter department to filter (e.g., IT, HR): ");
            string dept = Console.ReadLine();

            var result = employees
                         .Where(e => e.Department == dept)
                         .OrderBy(e => e.Salary);

            Console.WriteLine($"\nEmployees in '{dept}' department sorted by salary:\n");

            foreach (var emp in result)
            {
                Console.WriteLine($"ID: {emp.EmpID}, Name: {emp.Name}, Salary: {emp.Salary}");
            }

            if (!result.Any())
            {
                Console.WriteLine("No employees found in the specified department.");
            }
        }
    }
}
