using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using E_Commerce.Application.DTOs.Identitys;
using E_Commerce.Domain.Entities.Order;

namespace E_Commerce.Application.DTOs.Order
{
    public class OrderReturnDto
    {
        public Guid Id { get; set; }
        public string BuyerEmail { get; set; } = default!;
        public DateTimeOffset OrdetDate { get; set; }
        public ICollection<OrderItemDto> Items { get; set; } = [];
        public AddressDto ShipToAddress { get; set; } = default!;
        public string DelivaryMethod { get; set; } = default!;
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public decimal Subtotal { get; set; }
        public decimal DelivaryMethodCost { get; set; }
        public decimal Total { get; set; }

    }

}
