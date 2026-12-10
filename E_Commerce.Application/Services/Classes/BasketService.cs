using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using E_Commerce.Application.DTOs.Basckets;
using E_Commerce.Application.Result;
using E_Commerce.Application.Services.InterFace;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Basket;

namespace E_Commerce.Application.Services.Classes
{
    internal class BasketService : IBasketService
    {
        private readonly IBasketRepository _basket;
        private readonly IMapper _mapper;

        public BasketService(IBasketRepository basket , IMapper mapper)
        {
            _basket = basket;
            _mapper = mapper;
        }
        public async Task<Result<CustomerBasketDto?>> GetBasketAsync(string userId, CancellationToken ct = default)
        {
            var basket = await _basket.GetCustomerBasketAsync(userId, ct);
            var basketDto = _mapper.Map<CustomerBasketDto>(basket);
            return basket == null
                ? Result<CustomerBasketDto?>.Fail(Error.Failure("GetBasketAsync.Failure", "Failed to get basket"))
                : Result<CustomerBasketDto?>.Ok(basketDto);
        }

        public async Task<Result<CustomerBasketDto?>> CreateOrUpdateBasketAsync(CustomerBasketDto basket, TimeSpan TLV = default ,CancellationToken ct = default)
        {
            var basketEntity = _mapper.Map<CustomerBasket>(basket);
            var result = await _basket.CreateOrUpdateBasketAsync(basketEntity, TLV,ct);

            return result == null
                ? Result<CustomerBasketDto?>.Fail(Error.Failure("CreateOrUpdateBasketAsync.Failure", "Failed to create or update basket"))
                : Result<CustomerBasketDto?>.Ok(basket);
        }

        public async Task<Result<bool>> DeleteBasketAsync(string userId, CancellationToken ct = default)
        {
            var result = await _basket.DeleteBasketAsync(userId, ct);
            return result
                ? Result<bool>.Ok(true)
                : Result<bool>.Fail(Error.Failure("DeleteBasketAsync.Failure", "Failed to delete basket"));
        }
       
    }
}
