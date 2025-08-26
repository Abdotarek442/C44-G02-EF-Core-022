using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment.Data.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required]
        [Column("StudentFName", TypeName = "varchar(50)")]
        public string FName { get; set; }

        [Required]
        [Column("StudentLName", TypeName = "varchar(50)")]
        public string LName { get; set; }

        public string Address { get; set; }

        [Required]
        public int Age { get; set; }

        [Required]
        public int Dept_Id { get; set; }

    }
}
