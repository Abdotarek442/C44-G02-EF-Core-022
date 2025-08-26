using Assignment.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assingment.Data.Configurations
{
    internal class CourseConfigurations : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey( c => c.Course_Id); 

            builder.Property(c => c.Name)
                .HasColumnType("varchar(50)")
                .HasColumnName("CourseName")
                .IsRequired();

            builder.Property( c => c.Duration).IsRequired();

            builder.HasOne( c => c.CourseTopic)
                .WithMany( t => t.Courses)
                .HasForeignKey( c => c.TopicId)
                .OnDelete(DeleteBehavior.Restrict );

        }
    }
}
