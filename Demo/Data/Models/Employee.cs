using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Demo.Data.Models
{
    
    internal class Employee
    {
        [Key] 
        public int EmpId { get; set; }

        [Required]
        [Column("EmpName", TypeName = "varchar(50)")]
        
        public string Name { get; set; } 

        [Column("EmpSalary", TypeName = "decimal(10,2)")]
        [DataType(DataType.Currency)] 
        public decimal Salary { get; set; } 

        public int Age { get; set; }

        [Phone]
        public string PhoneNumber { get; set; }

        [EmailAddress] 
        [DataType(DataType.EmailAddress)] 
        public string Email { get; set; }

        [NotMapped] 
        public decimal NetSalary { get; set; }

        public Department? ManagedDepartment { get; set; } // navigation Property [ Optional ]
        // Relationship [ one to one ]

    }
}
