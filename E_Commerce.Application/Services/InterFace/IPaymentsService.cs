using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Application.DTOs.Basckets;
using E_Commerce.Application.Result;

namespace E_Commerce.Application.Services.InterFace
{
    public interface IPaymentsService
    {
        Task<Result<CustomerBasketDto>> CreateOrUpdatePaymentIntentAsync(string basketId,CancellationToken ct=default);
        Task PaymentSucceeded(string paymentIntentId);
        Task PaymentFailed(string paymentIntentId);
    }
}
