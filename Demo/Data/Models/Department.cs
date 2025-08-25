using System.ComponentModel.DataAnnotations.Schema;

namespace Demo.Data.Models
{
    internal class Department
    {
        public int DeptId { get; set; }
        public string Name { get; set; }

        public DateOnly? DateOfCreation { get; set; }

        public int Serial { get; set; }

        public Employee Manager { get; set; } // Navigation Property [ Mandatory ]

        [ForeignKey(nameof(Manager))]
        public int DeptManagerId { get; set; } // Foreign Key

        // Naming Fk:
        // NavProp+Id ==> ManagerId
        // NavProp+Pk ==> ManagerEmpId
        // TypeNavProp+Id ==> EmployeeId
        // TypeNavProp+Pk ==> EmployeeEmpId
    }
}
