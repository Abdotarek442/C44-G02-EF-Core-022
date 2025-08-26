using Assignment.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assingment.Data.Configurations
{
    internal class DepartmentConfigurations : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasKey( d => d.Dept_Id );

            builder.Property(d => d.Name)
                .HasColumnType("varchar(50)")
                .HasColumnName("DeptName")
                .IsRequired();

            builder.HasMany( d => d.Students)
                .WithOne( s => s.StudentDepartment )
                .HasForeignKey( s => s.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict );
        }
    }
}
