using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment.Data.Models
{
    public class Course
    {
        [Key]
        public int Course_Id { get; set; }

        [Required]
        [Column("CourseName", TypeName = "varchar(50)")]
        public string Name { get; set; }

        public string Description { get; set; }

        [Required]
        [Range(2,3)]
        public int Duration { get; set; }

        public Topic CourseTopic { get; set; } //Nav prop
        public int TopicId { get; set; }
    }
}
