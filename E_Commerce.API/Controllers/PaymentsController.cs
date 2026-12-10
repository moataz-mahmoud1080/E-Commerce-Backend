using E_Commerce.Application.Commen;
using E_Commerce.Application.DTOs.Basckets;
using E_Commerce.Application.Services.InterFace;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Stripe;

namespace E_Commerce.API.Controllers
{
    public class PaymentsController : ApiBaseController
    {
        private readonly IPaymentsService _paymentsService;
        private readonly IOptions<PaymentGatewaySettings> _stripeSettings;

        public PaymentsController(IPaymentsService paymentsService, IOptions<PaymentGatewaySettings> stripeSettings)
        {
            _paymentsService = paymentsService;
            _stripeSettings =stripeSettings;
        }
        //Create Or Update PaymentIntent
        //Post : BaseUrl/api/payments/{basketId}
        [Authorize]
        [HttpPost("{basketId}")]
        public async Task<ActionResult<CustomerBasketDto>> CreateOrUpdatePaymentIntent(string basketId, CancellationToken ct = default)
            => ToActionResult(await _paymentsService.CreateOrUpdatePaymentIntentAsync(basketId, ct));

        //Stripe Webhook
        //Post : BaseUrl/api/payments/webhook
        [HttpPost("webhook")]
        public async Task<IActionResult> StripeWebhook()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();

            try
            {
                var stripeEvent = EventUtility.ConstructEvent(
                    json,
                    Request.Headers["Stripe-Signature"],
                    _stripeSettings.Value.WebhookSecret);

                switch (stripeEvent.Type)
                {
                    case EventTypes.PaymentIntentSucceeded:

                        var succeededPaymentIntent = stripeEvent.Data.Object as PaymentIntent;

                        if (succeededPaymentIntent is not null)
                            await _paymentsService.PaymentSucceeded(succeededPaymentIntent.Id);

                        break;

                    case EventTypes.PaymentIntentPaymentFailed:

                        var failedPaymentIntent = stripeEvent.Data.Object as PaymentIntent;

                        if (failedPaymentIntent is not null)
                            await _paymentsService.PaymentFailed(failedPaymentIntent.Id);

                        break;

                    default:
                        break;
                }

                return Ok();
            }
            catch (StripeException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
