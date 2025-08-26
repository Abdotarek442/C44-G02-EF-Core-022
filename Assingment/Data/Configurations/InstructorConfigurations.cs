using Assignment.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assingment.Data.Configurations
{
    internal class InstructorConfigurations : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.ToTable("InstructorTable");

            builder.HasKey(i => i.Ins_Id);

            builder.Property(i => i.Name)
                .HasColumnType("varchar(50)")
                .HasColumnName("InsName")
                .IsRequired();

            builder.Property(i => i.Salary)
                .HasColumnType("decimal(10,2)")
                .HasAnnotation("DataType", "Currency");

            builder.HasMany(i => i.Departments)
                .WithOne(d => d.Manager)
                .HasForeignKey(d => d.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
