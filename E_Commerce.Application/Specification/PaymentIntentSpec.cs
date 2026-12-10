using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Domain.Entities.Order;

namespace E_Commerce.Application.Specification
{
    internal class PaymentIntentSpec :BaseSpecification<Order,Guid>
    {
        public PaymentIntentSpec(string paymentIntentId):base(o => o.PaymentIntentId == paymentIntentId)
        {
            
        }
    }
}
