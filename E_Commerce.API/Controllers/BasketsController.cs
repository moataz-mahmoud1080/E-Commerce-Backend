using System.Threading.Tasks;
using E_Commerce.API.Attributes;
using E_Commerce.Application.DTOs.Basckets;
using E_Commerce.Application.Services.InterFace;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    public class BasketsController : ApiBaseController
    {
        private readonly IBasketService _basketService;

        public BasketsController(IBasketService basketService)
        {
            _basketService = basketService;
        }
        //GET    /api/Baskets?id={id}    # Get basket
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(CustomerBasketDto),StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CustomerBasketDto>> GetBasket(string id ,CancellationToken ct=default)
        {
            var basket = await _basketService.GetBasketAsync(id, ct);
            return ToActionResult(basket);
        }


        //POST   /api/Baskets            # Create/Update basket
        [HttpPost]
        public async Task<ActionResult<CustomerBasketDto>> CreateOrUpdateBasket(CustomerBasketDto basket , CancellationToken ct)
        {
            var basketResult = await _basketService.CreateOrUpdateBasketAsync(basket, ct:ct);
            return ToActionResult(basketResult);
        }


        //DELETE /api/Baskets/{id}       # Delete basket

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteBasket(string id , CancellationToken ct)
        {
            var result = await _basketService.DeleteBasketAsync(id, ct);
            return ToActionResult(result);
        }

    }
}
