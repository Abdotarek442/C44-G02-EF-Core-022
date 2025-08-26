using Assignment.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assingment.Data.Configurations
{
    internal class TopicConfigurations : IEntityTypeConfiguration<Topic>
    {
        public void Configure(EntityTypeBuilder<Topic> builder)
        {
            builder.HasKey( t => t.Topic_Id );

            builder.Property(t => t.Name)
                .HasColumnType("varchar(50)")
                .HasColumnName("TopicName")
                .IsRequired();
        }
    }
}
