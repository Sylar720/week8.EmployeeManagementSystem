using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week8.EmployeeManagementSystem
{
    internal class Program
    {
        public class Employee
        {
            public string Name { get; set; }
            public string Position { get; set; }
            public decimal Salary { get; set; }
            public Employee(string name, string position, decimal salary)
            {
                Name = name;
                Position = position;
                Salary = salary;
            }
            public virtual void DisplayInfo()
            {
                Console.WriteLine($"Name: {Name}, Position: {Position}, Salary: {Salary:C}");
            }
        }
        class ConstructionWorker : Employee
        {
            public ConstructionWorker(string name, decimal salary)
                : base(name, "Construction Worker", salary)
            {
            }
            public override void DisplayInfo()
            {
                base.DisplayInfo();
            }
        }
        class Waiter : Employee
        {
            public Waiter(string name, decimal salary)
                : base(name, "Waiter", salary)
            {
            }
            public override void DisplayInfo()
            {
                base.DisplayInfo();
            }
        }
        class Lawyer : Employee
        {
            public Lawyer(string name, decimal salary)
                : base(name, "Lawyer", salary)
            {
            }
            public override void DisplayInfo()
            {
                base.DisplayInfo();
            }
        }
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>
            {
                new ConstructionWorker("John Doe", 40000),
                new Waiter("Jane Smith", 30000),
                new Lawyer("Alice Johnson", 80000)
            };
            //create a menu for the user to interact with
            while (true)
            {
                Console.Clear();
                Console.WriteLine("1. See all employees\n2. Add an employee\n3. Manage an employee\n4. Calculate total salary");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        foreach (var emp in employees)
                        {
                            emp.DisplayInfo();
                        }
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                        break;
                    case "2":
                        Console.WriteLine("Enter the employee's Name");
                        string newName = Console.ReadLine();
                        Console.WriteLine("Enter the employee's Position (Construction Worker, Waiter, Lawyer)");
                        string newPosition = Console.ReadLine();
                        if (newPosition != "Construction Worker" && newPosition != "Waiter" && newPosition != "Lawyer")
                        {
                            Console.WriteLine("Invalid position. Employee not added.");
                            Console.WriteLine("Press any key to continue...");
                            Console.ReadKey();
                            break;
                        }
                        Console.WriteLine("Enter the employee's Salary");
                        decimal newSalary = decimal.Parse(Console.ReadLine());  
                        switch (newPosition)
                        {
                            case "Construction Worker":
                                employees.Add(new ConstructionWorker(newName, newSalary));
                                break;
                            case "Waiter":
                                employees.Add(new Waiter(newName, newSalary));
                                break;
                            case "Lawyer":
                                employees.Add(new Lawyer(newName, newSalary));
                                break;
                            default:
                                Console.WriteLine("Invalid position. Employee not added.");
                                break;
                        }
                        break;
                    case "3":
                        Console.WriteLine("Enter the employee's Name to manage");
                        string manageName = Console.ReadLine();
                        var employee = employees.FirstOrDefault(e => e.Name.Equals(manageName, StringComparison.OrdinalIgnoreCase));
                        if (employee == null)
                        {
                            Console.WriteLine("Employee not found.");
                            Console.WriteLine("Press any key to continue...");
                            Console.ReadKey();
                            break;
                        }
                        Console.WriteLine("1. Update Salary\n2. Remove Employee");
                        string manageChoice = Console.ReadLine();
                        switch (manageChoice)
                        {
                            case "1":
                                Console.WriteLine("Enter the new Salary");
                                decimal updatedSalary = decimal.Parse(Console.ReadLine());
                                employee.Salary = updatedSalary;
                                Console.WriteLine("Salary updated.");
                                break;
                            case "2":
                                employees.Remove(employee);
                                Console.WriteLine("Employee removed.");
                                break;
                            default:
                                Console.WriteLine("Invalid choice.");
                                break;
                        }
                        break;
                    case "4":
                        decimal totalSalary = employees.Sum(e => e.Salary);
                        Console.WriteLine($"Total Salary of all employees: {totalSalary:C}");
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}
