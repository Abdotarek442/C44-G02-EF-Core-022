using Demo.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Demo.Data.Configurations
{
    internal class EmployeeConfigurations : IEntityTypeConfiguration<Employee>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Employee> builder)
        {
            
            builder.HasKey(e => e.EmpId); //Pk , Identity consraint [1,1]

            builder.Property<string>("EmpName"); //Create shadow property
            //shadow property ==> exist table [Database] but not exist in the model
            //modelBuilder.Entity<Employee>().Property(nameof(Employee.Name));
            builder.Property(e => e.Name)
                .HasColumnName("EmployeeName")
                .HasColumnType("varchar(50)")
                .IsRequired();

            builder.HasOne( e => e.ManagedDepartment) // navigation property
                   .WithOne(d => d.Manager) // navigation property
                   .HasForeignKey<Department>( d => d.DeptManagerId)
                   .OnDelete(DeleteBehavior.Restrict); // Restrict, Cascade, SetNull, NoAction

            //builder.HasOne<Department>()
            //      .WithOne() 
            //      .HasForeignKey<Department>(d => d.DeptManagerId)
            //      .OnDelete(DeleteBehavior.Restrict);

            builder.OwnsOne( e => e.EmpAddress , address => address.WithOwner() );

            builder.HasOne(e => e.EmployeeDepartment)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            //builder.HasOne<Department>() //If you delete the nav props
            //    .WithMany()
            //    .HasForeignKey(e => e.DepartmentId)
            //    .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
