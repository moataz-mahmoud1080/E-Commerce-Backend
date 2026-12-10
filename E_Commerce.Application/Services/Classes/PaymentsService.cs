using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using E_Commerce.Application.Commen;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Basckets;
using E_Commerce.Application.DTOs.Order;
using E_Commerce.Application.Result;
using E_Commerce.Application.Services.InterFace;
using E_Commerce.Application.Specification;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Order;
using E_Commerce.Domain.Entities.Product;
using Microsoft.Extensions.Options;

namespace E_Commerce.Application.Services.Classes
{
    internal class PaymentsService : IPaymentsService
    {
        private readonly IPaymentGetWay _payment;
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IOptions<PaymentGatewaySettings> _stripe;
        private readonly IMapper _mapper;

        public PaymentsService(IPaymentGetWay payment,
                                IBasketRepository basketRepository,
                                IUnitOfWork unitOfWork,
                                IOptions<PaymentGatewaySettings> stripeSettings,
                                IMapper mapper)
        {
            _payment = payment;
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
            _stripe= stripeSettings;
            _mapper = mapper;
        }

        public async Task<Result<CustomerBasketDto>> CreateOrUpdatePaymentIntentAsync(string basketId, CancellationToken ct = default)
        {
             // 2. Get Basket By Id From Basket Repo
             var basket =await _basketRepository.GetCustomerBasketAsync(basketId, ct);
            if(basket == null|| basket.Items.Count==0)
                 return Result<CustomerBasketDto>.Fail(Error.NotFound(" Basket Is Empty",$"Basket With Id {basketId} is not found"));

            var productIds = basket.Items.Select(i => i.Id).ToHashSet();
            var products = (await _unitOfWork.GetRepository<Product, int>()
                                              .GetAllAsync(new ProductWithSpecification(productIds), ct)).ToDictionary(z => z.Id);

            foreach (var item in basket.Items)
            {
                if (!products.TryGetValue(item.Id, out var product))
                    return Result<CustomerBasketDto>.Fail(Error.NotFound("Product.NotFound", $"The Product by ID:{item.Id} Is Not Found"));

             // 3. Validate Basket. items.price = Prodcut.Price
              item.Price = product.Price;
            }



            // 4. Get Delivery Method & Shipping Price
            if(!basket.DelivaryMethodId.HasValue)
                return Result<CustomerBasketDto>.Fail(Error.NotFound("DeliveryMethod.NotFound", $"The Delivery Method by ID:{basket.DelivaryMethodId} Is Not Found"));

           
            // 5. Retirving Delivery MEthod From DB Assign Price Of Basket = DeliveryMEthod.Price
            var deliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod, int>()
                                          .GetByIdAsync(basket.DelivaryMethodId.Value, ct);
            if (deliveryMethod is null)
                return Result<CustomerBasketDto>.Fail(Error.NotFound("DeliveryMethod.NotFound", $"The Delivery Method by ID:{basket.DelivaryMethodId} Is Not Found"));

            basket.ShappingPrice = deliveryMethod.Cost;
            // 5. SubTotal
            var subtotal = basket.Items.Sum(i=> i.Price * i.Quantity);

            // 6. Total = Subtotal + Shipping Pruce
            var amount = (long)(subtotal + (deliveryMethod.Cost) * 100m);
            //var total = subtotal + basket.ShappingPrice;
            // 7. check paymentIntentId  --> null create Payment else Update
            if(string.IsNullOrEmpty(basket.PaymentIntentId))
            {
                //create
                var result = await _payment.CreatePaymentIntentAsync(amount,_stripe.Value.DefulteCurrency,ct);
                basket.PaymentIntentId = result.PaymentIntentId;
                basket.ClientSecret = result.ClientSecret;
            }
            else
            {
                //Update
                await _payment.UpdatePaymentIntentAsync(basket.PaymentIntentId, amount, ct);
            }
            await _basketRepository.CreateOrUpdateBasketAsync(basket,TimeToLive:default,ct:ct);

            // 8. Mapping -- > Basket DTO
            return Result<CustomerBasketDto>.Ok(_mapper.Map<CustomerBasketDto>(basket));
        }

        public async Task PaymentSucceeded(string paymentIntentId)
        {
            var order = await _unitOfWork.GetRepository<Order,Guid>().GetByIdAsync(new PaymentIntentSpec(paymentIntentId),ct:default);
            if(order is null)
                throw new Exception($"Order With PaymentIntentId:{paymentIntentId} Not Found");
            order.Status = OrderStatus.PaymentReceived;
            await _unitOfWork.SaveChangesAsync(default);
        }
        public async Task PaymentFailed(string paymentIntentId)
        {
            var order = await _unitOfWork.GetRepository<Order, Guid>().GetByIdAsync(new PaymentIntentSpec(paymentIntentId), ct: default);
            if (order is null)
                throw new Exception($"Order With PaymentIntentId:{paymentIntentId} Not Found");
            order.Status = OrderStatus.PaymentFailed;
            await _unitOfWork.SaveChangesAsync(default);
        }

      
    }
}
