using E_Commerce.API.Attributes;
using E_Commerce.Application.Commen;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.Result;
using E_Commerce.Application.Services.InterFace;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    public class ProductsController(IProductService productService) : ApiBaseController
    {
        //GET All Products
        [Authorize]
        [HttpGet]
        [RedisCachAttribute(100)]
        public async Task<ActionResult<PaginatedResult<ProductDto>>> GetAllProducts([FromQuery]ProductQueryParams queryParams, CancellationToken ct)
        {
            // Implementation for getting all products
            var products = await productService.GetAllProductsAsync(queryParams, ct);
            return ToActionResult(products);
        }
        //GET Product By Id
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductDto>> GetProductById(int id, CancellationToken ct)
        {
            // Implementation for getting a product by id
            var product = await productService.GetProductByIdAsync(id, ct);
            return ToActionResult(product); 
        }
        //Get All Brands
        //Get : BaseUrl/api/products/brands
        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetAllBrands(CancellationToken ct)
        {
            // Implementation for getting all brands
            var brands = await productService.GetAllBrandsAsync(ct);
            return ToActionResult(brands);
        }

        //Get All Types
        //Get : BaseUrl/api/products/types
        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetAllTypes(CancellationToken ct)
        {
            // Implementation for getting all types
            var types = await productService.GetAllTypesAsync(ct);
            return ToActionResult(types);
        }

    }
}
