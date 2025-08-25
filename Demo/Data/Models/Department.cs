namespace Demo.Data.Models
{
    internal class Department
    {
        public int DeptId { get; set; }
        public string Name { get; set; }

        public DateOnly? DateOfCreation { get; set; }

        public int Serial { get; set; }
    }
}
