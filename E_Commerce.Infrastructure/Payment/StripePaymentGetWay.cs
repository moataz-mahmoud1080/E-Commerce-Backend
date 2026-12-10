using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Application.Commen;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.Result;
using Microsoft.Extensions.Options;
using Stripe;

namespace E_Commerce.Infrastructure.Payment
{
    internal class StripePaymentGetWay : IPaymentGetWay
    {
        private readonly PaymentIntentService _paymentIntentService = new();

        public StripePaymentGetWay(IOptions<PaymentGatewaySettings> options)
        {
            StripeConfiguration.ApiKey = options.Value.SecretKey;
        }
        // 0. Install Stipe.net Package
        // 1. Set Up Stripe API Key [Seceret Key]
        public async Task<PaymentIntentResult> CreatePaymentIntentAsync(decimal amount, string currency, CancellationToken ct = default)
        {
            var options = new PaymentIntentCreateOptions
            {
                Amount = (long)amount,
                Currency = currency.ToLower(),
                AllowedPaymentMethodTypes = ["card"]       
            };
            var intent = await _paymentIntentService.CreateAsync(options,cancellationToken:ct);
            return new PaymentIntentResult(intent.Id,intent.ClientSecret);
        }

        public async Task<PaymentIntentResult> UpdatePaymentIntentAsync(string paymentIntententId, decimal amount, CancellationToken ct = default)
        {
            var options = new PaymentIntentUpdateOptions
            {
                Amount = (long)amount
            };
            var intent = await _paymentIntentService.UpdateAsync(paymentIntententId, options, cancellationToken: ct);
            return new PaymentIntentResult(intent.Id, intent.ClientSecret);
        }
    }
}
