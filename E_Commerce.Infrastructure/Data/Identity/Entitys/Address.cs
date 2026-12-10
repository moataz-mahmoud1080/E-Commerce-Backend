using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Data.Identity.Entitys
{
    public class Address
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string City { get; set; } = default!;
        public string Street { get; set; } = default!;
        public string Counrty { get; set; } = default!;

        //Navigation Property
        public ApplicationUser User { get; set; } = default!;
        public string UserId { get; set; } = default!;



    }
}
