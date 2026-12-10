using System.ComponentModel.DataAnnotations;
using E_Commerce.Application.DTOs.Identitys;

namespace E_Commerce.Application.DTOs.Order
{
    public class OrderDto
    {
        [Required]
        public string BasketId { get; set; } = default!;
        [Required]
        public int DeliveryMethodId { get; set; }
        [Required]
        public AddressDto ShipToAddress { get; set; } = default!;
    }
}