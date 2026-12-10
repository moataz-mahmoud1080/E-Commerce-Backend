using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using E_Commerce.Application.Commen;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.Result;
using E_Commerce.Application.Services.InterFace;
using E_Commerce.Application.Specification;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Product;

namespace E_Commerce.Application.Services.Classes
{
    internal class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryParams queryParams, CancellationToken ct = default)
        {
            var spec = new ProductWithTypeAndBrand(queryParams);

            var product = await _unitOfWork.GetRepository<Product, int>().GetAllAsync(spec,ct);
            var productDtos = _mapper.Map<IReadOnlyList<ProductDto>>(product);


            var countSpec = new ProuductCountAsync(queryParams);
            var totalCount = await _unitOfWork.GetRepository<Product, int>().CountAsync(countSpec, ct);
            var result = new PaginatedResult<ProductDto>(queryParams.PageIndex, queryParams.PageSize, totalCount, productDtos);

            return Result<PaginatedResult<ProductDto>>.Ok(result);
        }
        public async Task<Result<ProductDto>> GetProductByIdAsync(int productId, CancellationToken ct = default)
        {
            var spec = new ProductWithTypeAndBrand(productId);

            var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(spec, ct);
            if(product is null)      
                return Result<ProductDto>.Fail(Error.NotFound("Product not found" ,$"Product With :{productId} Not Found"));
            return Result<ProductDto>.Ok(_mapper.Map<ProductDto>(product));

        }

        public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default)
        {
            var types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync(ct);
            var typeDtos = _mapper.Map<IReadOnlyList<TypeDto>>(types);
            return Result<IReadOnlyList<TypeDto>>.Ok(typeDtos);
        }

      
        public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default)
        {
            var brands = await _unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync(ct);
            var brandDtos = _mapper.Map<IReadOnlyList<BrandDto>>(brands);
            return Result<IReadOnlyList<BrandDto>>.Ok(brandDtos);
        }

    }
}
