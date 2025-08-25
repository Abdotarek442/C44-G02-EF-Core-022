using Demo.Data.Models;
using Microsoft.EntityFrameworkCore;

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
            //modelBuilder.Entity<Employee>().HasKey("EmpId");
            //modelBuilder.Entity<Employee>().HasKey(nameof(Employee.EmpId));
            modelBuilder.Entity<Employee>().HasKey(e => e.EmpId); //Pk , Identity consraint [1,1]

            //modelBuilder.Entity<Employee>().Property("EmpName"); //Throw exception
            modelBuilder.Entity<Employee>().Property<string>("EmpName"); //Create shadow property
            //shadow property ==> exist table [Database] but not exist in the model
            //modelBuilder.Entity<Employee>().Property(nameof(Employee.Name));
            modelBuilder.Entity<Employee>().Property(e => e.Name)
                .HasColumnName("EmployeeName")
                .HasColumnType("varchar(50)")
                .IsRequired();

            modelBuilder.Entity<Department>( d =>
            {
                d.ToTable("Departments", "Sales");
                d.HasKey(d => d.DeptId);
                //d.Property(d => d.DeptId).UseIdentityColumn(10,10);
                //d.Property(d => d.DeptId).ValueGeneratedNever(); //disable identity constraint
                //d.Property(d => d.DeptId).HasDefaultValueSql("NEWID()"); //Guid

                d.Property(d => d.Name)
                    .HasColumnType("varchar(20)")
                    .HasColumnName("DepartmentName");
                    //.IsRequired(false)
                    //.HasDefaultValue("No Name");

                d.Property(d => d.DateOfCreation)
                    .HasAnnotation("DataType", "Date")
                    //.HasDefaultValue(DateOnly.FromDateTime(DateTime.Now))
                    ////HasDefaultValue ==> Default value will be set with date of migration creation
                    //.HasDefaultValueSql("GETDATE()");
                    ////HasDefaultValueSql ==> insert date of record creation , when you update the record it will not change , you can manually change it
                    .HasComputedColumnSql("GETDATE())"); // LastUpdatedAt
                    ////HasComputedColumnSql ==> insert date of record creation , when you update the record it will change automatically , you can't manually change it
                    
                    d.Ignore(d => d.Serial);
            });

        }

        public DbSet<Employee> Employees { get; set; }

        //public DbSet<Department> Departments { get; set; }
    }
}
