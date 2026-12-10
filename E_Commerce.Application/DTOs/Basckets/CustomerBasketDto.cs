using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Domain.Entities.Basket;

namespace E_Commerce.Application.DTOs.Basckets
{
    public class CustomerBasketDto
    {
        public string Id { get; set; } = default!;
        public ICollection<BasketItemDto> Items { get; set; } = [];
        public string? PaymentIntentId { get; set; }
        public string? ClientSecret { get; set; }
        public int? DelivaryMethodId { get; set; }
        public decimal? ShappingPrice { get; set; }

    }
}
