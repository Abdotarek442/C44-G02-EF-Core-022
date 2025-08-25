using Demo.Data;
using Demo.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using CompanyDbContext dbContext = new CompanyDbContext();

            dbContext.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.TrackAll; // Default behavior

            #region CRUD Operations

            #region Create

            //Employee employee1 = new Employee
            //{
            //    Name = "Mohamed",
            //    Salary = 5000,
            //    Age = 20,
            //    Email = "M@gmail.com",
            //    PhoneNumber = "01112345678",

            //};
            //// Required keyword ==> Compiler will ensure that the property is not null when the object is created [ Compile-Time ]
            //// Required Attribute ==> EF Core will ensure that the property is not null when saving to the database [ Run-Time ]

            ////EntityState entityState = dbContext.Entry<Employee>(employee1).State;
            //Console.WriteLine(dbContext.Entry<Employee>(employee1).State); //Detached
            //Console.WriteLine($"Id ==> {employee1.EmpId}");

            //// Add ==> 4 ways

            //dbContext.Employees.Add(employee1); // Change the state to Added

            ////dbContext.Set<Employee>().Add(employee1); // If you don't have DbSet Property

            ////dbContext.Add(employee1);

            ////// Deatched ==> Added

            //dbContext.Entry(employee).State = EntityState.Added;

            //Console.WriteLine("After Add:");
            //Console.WriteLine(dbContext.Entry<Employee>(employee1).State); //Added
            //Console.WriteLine($"Id ==> {employee1.EmpId}");

            //dbContext.SaveChanges(); // Execute Insert Command to the Database
            //Console.WriteLine("After SaveChanges:");
            //Console.WriteLine(dbContext.Entry<Employee>(employee1).State); //Unchanged
            //Console.WriteLine($"Id ==> {employee1.EmpId}");


            #endregion

            #region Read

            ////var employee = dbContext.Employees.Where( e => e.EmpId == 1).FirstOrDefault();
            ////var employee = dbContext.Employees.FirstOrDefault( e => e.EmpId == 1);
            //var employee = dbContext.Employees.AsNoTracking().SingleOrDefault(e => e.EmpId == 1); 
            //if (employee is not null)
            //{
            //    Console.WriteLine($"State : {dbContext.Entry(employee).State}");
            //    Console.WriteLine($"Id: {employee.EmpId}");
            //    Console.WriteLine($"Name: {employee.Name}");
            //    Console.WriteLine($"Salary: {employee.Salary}");
            //    Console.WriteLine($"Age: {employee.Age}");
            //    Console.WriteLine($"Email: {employee.Email}");
            //    Console.WriteLine($"Phone: {employee.PhoneNumber}");
            //}
            //else
            //    Console.WriteLine("Employee Not Found");

            #endregion

            #region Update

            //var employee = (from e in dbContext.Employees
            //               where e.EmpId == 1
            //               select e).FirstOrDefault();

            //if (employee is not null)
            //{
            //    Console.WriteLine($"State : {dbContext.Entry(employee).State}");
            //    Console.WriteLine($"Old salary = {employee.Salary}");
            //    employee.Salary += 10000;
            //    Console.WriteLine("After update:");
            //    Console.WriteLine($"State : {dbContext.Entry(employee).State}");
            //    Console.WriteLine($"New salary = {employee.Salary}");
            //    dbContext.SaveChanges();
            //    Console.WriteLine("After SaveChanges:");
            //    Console.WriteLine($"State : {dbContext.Entry(employee).State}");
            //}
            //else
            //    Console.WriteLine("Employee Not Found");

            //if (employee is not null)
            //{
            //    Console.WriteLine($"State : {dbContext.Entry(employee).State}");
            //    Console.WriteLine($"Old salary = {dbContext.Entry(employee).OriginalValues["Salary"]}");
            //    Console.WriteLine($"New salary = {dbContext.Entry(employee).CurrentValues["Salary"]}");

            //    employee.Salary += 10000;
            //    Console.WriteLine("After update:");
            //    Console.WriteLine($"State : {dbContext.Entry(employee).State}");
            //    Console.WriteLine($"Old salary = {dbContext.Entry(employee).OriginalValues["Salary"]}");
            //    Console.WriteLine($"New salary = {dbContext.Entry(employee).CurrentValues["Salary"]}"); dbContext.SaveChanges();
            //    Console.WriteLine("After SaveChanges:");
            //    Console.WriteLine($"State : {dbContext.Entry(employee).State}");
            //    Console.WriteLine($"Old salary = {dbContext.Entry(employee).OriginalValues["Salary"]}");
            //    Console.WriteLine($"New salary = {dbContext.Entry(employee).CurrentValues["Salary"]}");
            //}
            //else
            //    Console.WriteLine("Employee Not Found");

            #endregion

            #region Delete

            //var employee = (from e in dbContext.Employees
            //                where e.EmpId == 1
            //                select e).FirstOrDefault();

            //if (employee is not null)
            //{
            //    Console.WriteLine($"State : {dbContext.Entry(employee).State}");

            //    // Delete ==> 4 ways
            //    dbContext.Employees.Remove(employee);
            //    //dbContext.Set<Employee>().Remove(employee); // If you don't have DbSet Property
            //    //dbContext.Remove(employee);
            //    //dbContext.Entry(employee).State = EntityState.Deleted;

            //    Console.WriteLine("After delete:");
            //    Console.WriteLine($"State : {dbContext.Entry(employee).State}");
            //    dbContext.SaveChanges();
            //    Console.WriteLine("After SaveChanges:");
            //    Console.WriteLine($"State : {dbContext.Entry(employee).State}"); // Detached
            //}

            #endregion


            #endregion

        }
    }
}
