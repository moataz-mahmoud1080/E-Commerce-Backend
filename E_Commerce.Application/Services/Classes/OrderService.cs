using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using E_Commerce.Application.DTOs.Order;
using E_Commerce.Application.Result;
using E_Commerce.Application.Services.InterFace;
using E_Commerce.Application.Specification;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Order;
using E_Commerce.Domain.Entities.Product;

namespace E_Commerce.Application.Services.Classes
{
    internal class OrderService : IOrderService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public OrderService(IBasketRepository basketRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<OrderReturnDto>> CreateOrderAsync(OrderDto orderDto, string email, CancellationToken ct = default)
        {
            // 1. Get Basket From Basket Repo
            var basket = await _basketRepository.GetCustomerBasketAsync(orderDto.BasketId, ct);
            if (basket is null)
                    return Result<OrderReturnDto>.Fail(Error.NotFound("Basket.NotFound", $"The Basket by ID:{orderDto.BasketId} Is Not Found"));
            if (basket.Items.Count() == 0)
                return Result<OrderReturnDto>.Fail(Error.Failure("Basket.Empty", $"The Basket by ID:{basket.Id} Is Empty"));

            // 2. Get Selected Items On Basket From Product Repo
            var orderItems = new List<OrderItem>(basket.Items.Count());
            var productIds = basket.Items.Select(i => i.Id).ToHashSet();
            var products = (await _unitOfWork.GetRepository<Product, int>()
                                              .GetAllAsync(new ProductWithSpecification(productIds), ct)).ToDictionary(z => z.Id);


            foreach (var item in basket.Items)
            {
                if (!products.TryGetValue(item.Id, out var product))
                    return Result<OrderReturnDto>.Fail(Error.NotFound("Product.NotFound", $"The Product by ID:{item.Id} Is Not Found"));

                orderItems.Add(new OrderItem
                {
                    Price = product.Price,
                    Quantity = item.Quantity,

                    Product = new ProductItemOrder
                    {
                        ProductId = product.Id,
                        ProductName = product.Name,
                        PictureUrl = product.PictureUrl
                    }
                });
            }


            // 3. Shipping Address
            var orderAddress = _mapper.Map<OrderAddress>(orderDto.ShipToAddress);

            // 4. Delivery Methods
            var deliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod, int>()
                                           .GetByIdAsync(orderDto.DeliveryMethodId, ct);
            if (deliveryMethod is null)
                return Result<OrderReturnDto>.Fail(Error.NotFound("DeliveryMethod.NotFound", $"The Delivery Method by ID:{orderDto.DeliveryMethodId} Is Not Found"));

            var existingOrder = await _unitOfWork.GetRepository<Order, Guid>()
                                                .GetByIdAsync(new PaymentIntentSpec(basket.PaymentIntentId), ct);
            if (existingOrder is not null)
              _unitOfWork.GetRepository<Order, Guid>().Remove(existingOrder);
            
            // 5. SubTotal
            var subTotal = orderItems.Sum(i => i.Price * i.Quantity);

            // 6. Creat Order
            var order = new Order(email, orderAddress, deliveryMethod, subTotal, orderItems,basket.PaymentIntentId);

            _unitOfWork.GetRepository<Order, Guid>().Add(order);
            // 7. Save To The DB        
            var result = await _unitOfWork.SaveChangesAsync(ct);
            if (result <= 0)
                return Result<OrderReturnDto>.Fail(Error.Failure("Order.CreationFailed", "The Order Creation Has Been Failed"));
            else
            {
                await _basketRepository.DeleteBasketAsync(basket.Id, ct);
                var orderReturnDto = _mapper.Map<OrderReturnDto>(order);
                return Result<OrderReturnDto>.Ok(orderReturnDto);
            }
        }
        public async Task<Result<IReadOnlyList<OrderReturnDto>>> GetAllOrdersForUserAsync(string email, CancellationToken ct = default)
        {
            var orders = await _unitOfWork.GetRepository<Order, Guid>()
                                  .GetAllAsync(new OrderSpecification(email), ct);
           if(orders.Any())
                return Result<IReadOnlyList<OrderReturnDto>>
                    .Ok(_mapper.Map<IReadOnlyList<OrderReturnDto>>(orders));

           else
                return Result<IReadOnlyList<OrderReturnDto>>.
                    Fail(Error.NotFound("Order.NotFound", $"The Orders For User:{email} Is Not Found"));
        }
        public async Task<Result<OrderReturnDto>> GetOrderByIdAndEmailForUserAsync(Guid id, string email, CancellationToken ct = default)
        {

            var order = await _unitOfWork.GetRepository<Order, Guid>()
                                  .GetByIdAsync(new OrderSpecification(id, email), ct);

            if (order is null)
                return Result<OrderReturnDto>.Fail(Error.NotFound("Order.NotFound", $"The Order by ID:{id} For User:{email} Is Not Found"));
            else
                return Result<OrderReturnDto>.Ok(_mapper.Map<OrderReturnDto>(order));
        }
        public async Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetAllDeliveryMethodsAsync(CancellationToken ct = default)
        {
            var delivarymethods= await _unitOfWork.GetRepository<DeliveryMethod, int>()
                                               .GetAllAsync(ct: ct);
            if(delivarymethods.Any())
                return Result<IReadOnlyList<DeliveryMethodDto>>.Ok(_mapper.Map<IReadOnlyList<DeliveryMethodDto>>(delivarymethods));
            else
                return Result<IReadOnlyList<DeliveryMethodDto>>.Fail(Error.NotFound("DeliveryMethod.NotFound", "The Delivery Methods Is Not Found"));
        }

    }
}
