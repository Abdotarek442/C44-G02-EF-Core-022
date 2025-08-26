using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment.Data.Models
{
    [Table("InstructorTable")]
    public class Instructor
    {
        [Key]
        public int Ins_Id { get; set; }

        [Required]
        [Column("InsName", TypeName = "varchar(50)")]
        public string Name { get; set; }

        [Required]
        public double Bouns { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [DataType(DataType.Currency)]
        public double Salary { get; set; }

        public string Address { get; set; }

        public double HourRate { get; set; }

        public ICollection<Department> Departments { get; set; } = new HashSet<Department>();

        public int Dept_Id { get; set; } //Work on Relation [Many - Many]
    }
}
