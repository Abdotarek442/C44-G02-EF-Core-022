using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment.Data.Models
{
    public class Topic
    {
        [Key]
        public int Topic_Id { get; set; }     

        [Required]
        [Column("TopicName", TypeName = "varchar(50)")]
        public string Name { get; set; }

        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();
    }
}
