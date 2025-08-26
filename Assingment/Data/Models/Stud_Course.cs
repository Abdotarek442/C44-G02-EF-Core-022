using Microsoft.EntityFrameworkCore;

namespace Assingment.Data.Models
{
    [Keyless]
    internal class Stud_Course
    {
        public int Course_ID { get; set; }

        public int Stud_ID { get; set; }

        public double Grade { get; set; }
    }
}
