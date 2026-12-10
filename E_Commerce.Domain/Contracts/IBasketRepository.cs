using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Domain.Entities.Basket;

namespace E_Commerce.Domain.Contracts
{
    public interface IBasketRepository
    {
        //Get Basket : Take BasketId and Return Customer Basket
        Task<CustomerBasket?> GetCustomerBasketAsync(string basketId ,CancellationToken ct=default);

        //Create Or Update Basket : Take Customer Basket and TTL (time to live) and Return Basket After Creation or update
        Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket , TimeSpan TimeToLive , CancellationToken ct=default);

        //Delete Basket : Take BasketId and Return True if Deleted and False if not
        Task<bool> DeleteBasketAsync(string basketId , CancellationToken ct=default);

    }
}
