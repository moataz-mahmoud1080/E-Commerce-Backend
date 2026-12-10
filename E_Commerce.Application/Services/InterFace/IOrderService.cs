using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Application.DTOs.Order;
using E_Commerce.Application.Result;

namespace E_Commerce.Application.Services.InterFace
{
    public interface IOrderService
    {
        Task<Result<OrderReturnDto>> CreateOrderAsync(OrderDto orderDto, string email,CancellationToken ct =default);
        Task<Result<IReadOnlyList<OrderReturnDto>>> GetAllOrdersForUserAsync(string email, CancellationToken ct = default);
        Task<Result<OrderReturnDto>> GetOrderByIdAndEmailForUserAsync(Guid id,string email, CancellationToken ct = default);
        Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetAllDeliveryMethodsAsync(CancellationToken ct = default);

    }
}
