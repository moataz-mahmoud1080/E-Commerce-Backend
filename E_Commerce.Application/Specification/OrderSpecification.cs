using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Domain.Entities.Order;

namespace E_Commerce.Application.Specification
{
    internal class OrderSpecification :BaseSpecification<Order,Guid>
    {
        public OrderSpecification(string email):base(e=>e.BuyerEmail==email)
        {
            AddInclude(e => e.Items);
            AddInclude(e=>e.DeliveryMethod);
            AddOrderByDescending(e => e.OrdetDate);

        }
        public OrderSpecification(Guid id,string email):base(e=>e.BuyerEmail == email && e.Id == id)
        {
            AddInclude(e => e.Items);
            AddInclude(e=>e.DeliveryMethod);
        }
    }
}
