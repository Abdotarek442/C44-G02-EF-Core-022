using Demo.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Demo.Data
{
    internal class CompanyDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=CompanyDb;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration<Employee>(new Configurations.EmployeeConfigurations());
            modelBuilder.ApplyConfiguration(new Configurations.DepartmentConfigurations());

            //// Alternatively, you can apply all configurations from the assembly:
            //modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public DbSet<Employee> Employees { get; set; }

        //public DbSet<Department> Departments { get; set; }
    }
}
