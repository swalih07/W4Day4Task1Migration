using MigrationTask.Data;
using MigrationTask.Model;
using System;
using System.Linq;

class Program
{
    static void Main()
    {
        using var context = new AppDbContext();

        while (true)
        {
            Console.WriteLine("\n--- Employee Management ---");
            Console.WriteLine("1. Add Employee");
            Console.WriteLine("2. Fetch All Employees");
            Console.WriteLine("3. Fetch Employee by Id");
            Console.WriteLine("4. Update Employee");
            Console.WriteLine("5. Delete Employee");
            Console.WriteLine("6. Filter Employees by Salary");
            Console.WriteLine("0. Exit");
            Console.Write("Choice: ");

            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1: AddEmployee(context); break;
                case 2: GetAllEmployees(context); break;
                case 3: GetEmployeeById(context); break;
                case 4: UpdateEmployee(context); break;
                case 5: DeleteEmployee(context); break;
                case 6: FilterBySalary(context); break;
                case 0: return;
            }
        }
    }

    // CREATE
    static void AddEmployee(AppDbContext context)
    {
        var emp = new Employee();

        Console.Write("Name: ");
        emp.Name = Console.ReadLine();

        Console.Write("Salary: ");
        emp.Salary = Convert.ToDecimal(Console.ReadLine());

        Console.Write("Joining Date (yyyy-mm-dd): ");
        emp.JoiningDate = Convert.ToDateTime(Console.ReadLine());

        context.Employees.Add(emp);
        context.SaveChanges();

        Console.WriteLine("Employee added");
    }

    // READ ALL
    static void GetAllEmployees(AppDbContext context)
    {
        var employees = context.Employees.ToList();

        foreach (var e in employees)
            Console.WriteLine($"{e.Id} | {e.Name} | {e.Salary} | {e.JoiningDate:d}");
    }

    // READ BY ID
    static void GetEmployeeById(AppDbContext context)
    {
        Console.Write("Enter Id: ");
        int id = Convert.ToInt32(Console.ReadLine());

        var emp = context.Employees.Find(id);

        if (emp == null)
        {
            Console.WriteLine("Employee not found");
            return;
        }

        Console.WriteLine($"{emp.Id} | {emp.Name} | {emp.Salary}");
    }

    // UPDATE
    static void UpdateEmployee(AppDbContext context)
    {
        Console.Write("Enter Id: ");
        int id = Convert.ToInt32(Console.ReadLine());

        var emp = context.Employees.Find(id);
        if (emp == null)
        {
            Console.WriteLine("Employee not found");
            return;
        }

        Console.Write("New Name: ");
        emp.Name = Console.ReadLine();

        Console.Write("New Salary: ");
        emp.Salary = Convert.ToDecimal(Console.ReadLine());

        Console.Write("New Joining Date: ");
        emp.JoiningDate = Convert.ToDateTime(Console.ReadLine());

        context.SaveChanges();
        Console.WriteLine("Employee updated");
    }

    // DELETE
    static void DeleteEmployee(AppDbContext context)
    {
        Console.Write("Enter Id: ");
        int id = Convert.ToInt32(Console.ReadLine());

        var emp = context.Employees.Find(id);
        if (emp == null)
        {
            Console.WriteLine("Employee not found");
            return;
        }

        context.Employees.Remove(emp);
        context.SaveChanges();
        Console.WriteLine("Employee deleted");
    }

    // FILTER
    static void FilterBySalary(AppDbContext context)
    {
        Console.Write("Minimum Salary: ");
        decimal salary = Convert.ToDecimal(Console.ReadLine());

        var employees = context.Employees
                               .Where(e => e.Salary >= salary)
                               .ToList();

        foreach (var e in employees)
            Console.WriteLine($"{e.Id} | {e.Name} | {e.Salary}");
    }
}
