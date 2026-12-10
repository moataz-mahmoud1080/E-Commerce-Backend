using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Domain.Commen;

namespace E_Commerce.Domain.Entities.Order
{
    public class Order :BaseEntity<Guid>
    {
        public Order()
        {
            
        }
        public Order(string buyerEmail, OrderAddress shipToAddress,
            DeliveryMethod deliveryMethod, decimal subtotal,
            ICollection<OrderItem> items, string paymentIntentId)
        {
            BuyerEmail = buyerEmail;
            ShipToAddress = shipToAddress;
            DeliveryMethod = deliveryMethod;
            Subtotal = subtotal;
            Items = items;
            PaymentIntentId = paymentIntentId;
        }
        public string PaymentIntentId { get; set; }
        public string BuyerEmail { get; set; } = default!;
        public OrderAddress ShipToAddress { get; set; } = default!;
        public DeliveryMethod DeliveryMethod { get; set; } = default!; //1:M 
        public decimal Subtotal { get; set; }
        public ICollection<OrderItem> Items { get; set; } = [];
        public DateTimeOffset OrdetDate { get; set; } = DateTimeOffset.UtcNow;
        public int DeliveryMethodId { get; set; }//FK
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public decimal GetTotal() => Subtotal + (DeliveryMethod?.Cost??0);


    }
}
