using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Application.DTOs.Basckets;
using E_Commerce.Application.Result;

namespace E_Commerce.Application.Services.InterFace
{
    public interface IBasketService
    {
        //Get the basket for a specific user by their userId
        Task<Result<CustomerBasketDto?>> GetBasketAsync(string userId, CancellationToken ct = default);

        //Create Or Update Basket : Take Customer Basket and Return Basket After Creation or update
        Task<Result<CustomerBasketDto?> >CreateOrUpdateBasketAsync(CustomerBasketDto basket,TimeSpan TLV =default, CancellationToken ct = default);

        Task<Result<bool>> DeleteBasketAsync(string userId, CancellationToken ct = default);


    }
}
