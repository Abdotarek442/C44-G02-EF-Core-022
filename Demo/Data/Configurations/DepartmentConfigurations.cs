using Demo.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace Demo.Data.Configurations
{
    internal class DepartmentConfigurations : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
           
             builder.ToTable("Departments", "Sales");
             builder.HasKey(d => d.DeptId);
            
             builder.Property(d => d.Name)
                    .HasColumnType("varchar(20)")
                    .HasColumnName("DepartmentName");
            
            builder.Property(d => d.DateOfCreation)
                    .HasAnnotation("DataType", "Date")
                    .HasComputedColumnSql("GETDATE()"); 

            builder.Ignore(d => d.Serial);

            //builder.HasOne(d => d.Manager) // navigation property
            //       .WithOne(e => e.ManagedDepartment) // navigation property
            //       .HasForeignKey<Department>(d => d.DeptManagerId)
            //       .OnDelete(DeleteBehavior.Restrict); // Restrict, Cascade, SetNull, NoAction

            //builder.HasOne<Employee>()
            //       .WithOne()
            //       .HasForeignKey<Department>(d => d.DeptManagerId)
            //       .OnDelete(DeleteBehavior.Restrict); // Restrict, Cascade, SetNull, NoAction



            //builder.HasMany(d => d.Employees)
            //    .WithOne(e => e.EmployeeDepartment)
            //    .HasForeignKey(e => e.DepartmentId)
            //    .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
