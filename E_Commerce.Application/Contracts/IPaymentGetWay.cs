using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Application.Commen;
using E_Commerce.Application.Result;

namespace E_Commerce.Application.Contracts
{
    public interface IPaymentGetWay
    {
        Task<PaymentIntentResult> CreatePaymentIntentAsync(decimal amount,string currency,CancellationToken ct =default);
        Task<PaymentIntentResult> UpdatePaymentIntentAsync(string paymentIntententId, decimal amount, CancellationToken ct =default);

    }
}
