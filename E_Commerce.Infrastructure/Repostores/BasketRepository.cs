using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Basket;
using StackExchange.Redis;

namespace E_Commerce.Infrastructure.Repostores
{
    internal class BasketRepository : IBasketRepository
    {
        private readonly IDatabase _database;
        public BasketRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase(); // Get the Redis database instance from the connection multiplexer
        }
        public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan TimeToLive, CancellationToken ct = default)
        {
            // لو الـ TimeToLive مبعوتة بـ 0 أو قيمة سالبة، نضع قيمة افتراضية صالحة (مثلاً 30 يوم)
            if (TimeToLive <= TimeSpan.Zero)
            {
                TimeToLive = TimeSpan.FromDays(30);
            }

            var value = JsonSerializer.Serialize(basket);
            var result = await _database.StringSetAsync(basket.Id, value, TimeToLive);

            return result ? basket : null;
        }

        public async Task<bool> DeleteBasketAsync(string basketId, CancellationToken ct = default)
        => await _database.KeyDeleteAsync(basketId); // Delete the basket from Redis using the provided basketId

        public async Task<CustomerBasket?> GetCustomerBasketAsync(string basketId, CancellationToken ct = default)
        {
            var basket =await _database.StringGetAsync(basketId); // Retrieve the serialized basket from Redis using the provided basketId
            return basket.IsNullOrEmpty ? null : JsonSerializer.Deserialize<CustomerBasket>(basket!); // Deserialize the JSON string back into a CustomerBasket object if it exists, otherwise return null
        }
    }
}
