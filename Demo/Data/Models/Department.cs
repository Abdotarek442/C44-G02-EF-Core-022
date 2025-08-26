using System.ComponentModel.DataAnnotations.Schema;

namespace Demo.Data.Models
{
    internal class Department
    {
        public int DeptId { get; set; }
        public string Name { get; set; }

        public DateOnly? DateOfCreation { get; set; }

        public int Serial { get; set; }

        [InverseProperty(nameof(Employee.ManagedDepartment))] //Relationship 2 nav [Manager - ManagedDepartment]
        public Employee Manager { get; set; } // Navigation Property [ Mandatory ]

        [ForeignKey(nameof(Manager))]
        public int DeptManagerId { get; set; } // Foreign Key

        // Naming Fk:
        // NavProp+Id ==> ManagerId
        // NavProp+Pk ==> ManagerEmpId
        // TypeNavProp+Id ==> EmployeeId
        // TypeNavProp+Pk ==> EmployeeEmpId

        //public List<Employee> Employees { get; set; }

        [InverseProperty(nameof(Employee.EmployeeDepartment))] //Relationship 2 nav [Employees - EmployeeDepartment]
        public ICollection<Employee> Employees { get; set; } = new HashSet<Employee>(); // ICollection has more options than IEnumerable

    }
}
