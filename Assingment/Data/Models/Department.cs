using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment.Data.Models
{
    public class Department
    {
        [Key]
        public int Dept_Id { get; set; }

        [Required]
        [Column("DeptName", TypeName = "varchar(50)")]
        public string Name { get; set; }

        public Instructor Manager { get; set; }
        public int InstructorId { get; set; }

        public DateTime HiringDate { get; set; }

        public ICollection<Student> Students { get; set; } = new HashSet<Student>();
    }
}
