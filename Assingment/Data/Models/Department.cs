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
        [Required]
        public int Ins_Id { get; set; }

        public DateTime HiringDate { get; set; }
    }
}
