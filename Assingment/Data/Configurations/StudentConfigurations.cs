using Assignment.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assingment.Data.Configurations
{
    internal class StudentConfigurations : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey( s => s.StudentId );

            builder.Property(s => s.FName)
                .HasColumnType("varchar(50)")
                .HasColumnName("StudentFName")
                .IsRequired();

            builder.Property(s => s.LName)
               .HasColumnType("varchar(50)")
               .HasColumnName("StudentLName")
               .IsRequired();

        }
    }
}
