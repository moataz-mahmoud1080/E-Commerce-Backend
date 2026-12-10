using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace E_Commerce.Infrastructure.Data.Identity.Entitys
{
    public class ApplicationUser :IdentityUser
    {
        public string DisplayName { get; set; } = default!;

        public Address? Address { get; set; }
    }
}
