using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.DTOs.Identitys
{
    public class RegisterDto
    {
        //  Email , Password ,Display Name ,Phone Number
        [Required,EmailAddress]
        public string Email { get; set; } = default!;
        [Required,MinLength(8)]
        public string Password { get; set; } = default!;
        [Required]
        public string UserName { get; set; } = default!;
        [Required]
        public string DisplayName { get; set; } = default!;
        public string? PhoneNumber { get; set; }
    }
}
