using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Commen
{
    public class IidentityUserResult
    {
        public IidentityUserResult(string id, string? email, string? userName, string displayNamy)
        {
            Id = id;
            Email = email;
            UserName = userName;
            DisplayNamy = displayNamy;
        }
        public IidentityUserResult()
        {
        }

        public string Id { get; set; } = default!;
        public string? Email { get; set; }
        public string? UserName { get; set; } 
        public string DisplayNamy { get; set; } = default!;
    }
}
