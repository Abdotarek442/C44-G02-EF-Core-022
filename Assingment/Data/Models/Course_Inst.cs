using Microsoft.EntityFrameworkCore;

namespace Assingment.Data.Models
{
    [Keyless]
    internal class Course_Inst
    {
        public int Course_ID { get; set; }

        public int Inst_ID { get; set; }

        public int Evaluate { get; set; }


    }
}
