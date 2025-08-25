using Microsoft.EntityFrameworkCore;

namespace Demo.Data.Models
{
    //[Owned]
    //[Keyless]
    internal class Address
    {
        //public int Id { get; set; }
        public string City { get; set; }

        public string Country { get; set; }

        public string Street { get; set; }
    }
}
