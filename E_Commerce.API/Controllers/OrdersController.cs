using E_Commerce.Application.DTOs.Order;
using E_Commerce.Application.Services.InterFace;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    public class OrdersController : ApiBaseController
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }
        //POST : BaseUrl/api/Orders
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<OrderReturnDto>> CreateOrder(OrderDto orderDto, CancellationToken ct)
            =>ToActionResult( await _orderService.CreateOrderAsync(orderDto, GetEmailFromToken(), ct));


        //GET : BaseUrl/api/Orders
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<OrderReturnDto>>> GetAllOrdersForUser(CancellationToken ct)
            =>ToActionResult(await _orderService.GetAllOrdersForUserAsync(GetEmailFromToken(), ct));

        //GET : BaseUrl/api/Orders{id}
        [Authorize]
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<OrderReturnDto>> GetOrderByIdAndEmailForUser(Guid id, CancellationToken ct)
            =>ToActionResult(await _orderService.GetOrderByIdAndEmailForUserAsync(id, GetEmailFromToken(), ct));


        //GET : BaseUrl/api/Orders/deliverymethods
        [AllowAnonymous]
        [HttpGet("deliverymethods")]
        public async Task<ActionResult<IReadOnlyList<DeliveryMethodDto>>> GetAllDeliveryMethods(CancellationToken ct)
            =>ToActionResult(await _orderService.GetAllDeliveryMethodsAsync(ct));
    }
}
