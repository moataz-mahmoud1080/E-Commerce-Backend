using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Application.Commen;
using E_Commerce.Domain.Entities.Product;

namespace E_Commerce.Application.Specification
{
    internal class ProductWithTypeAndBrand :BaseSpecification<Product,int>
    {
        // This constructor is used to get all products with their types and brands
        public ProductWithTypeAndBrand(ProductQueryParams queryParams) :base(p=>
                (!queryParams.BrandId.HasValue || p.BrandId==queryParams.BrandId.Value)
                &&
                (!queryParams.TypeId.HasValue || p.TypeId == queryParams.TypeId.Value)
                  &&
                (string.IsNullOrEmpty(queryParams.SearchValue) || p.Name.ToLower().Contains(queryParams.SearchValue.ToLower())))
              
        {
            AddInclude(p => p.ProductTypes);
            AddInclude(p => p.ProductBrands);
            switch(queryParams.Sort)
            {
                case ProuductSortingOptions.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;
                case ProuductSortingOptions.NameDesc:
                   AddOrderByDescending(p => p.Name);
                    break;
                case ProuductSortingOptions.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;
                case ProuductSortingOptions.PriceDesc:
                    AddOrderByDescending(p => p.Price);
                    break;
                default:
                    AddOrderBy(p => p.Id);
                    break;
            }

            ApplyPaging(queryParams.PageSize,queryParams.PageIndex);
        }

        // This constructor is used to get a specific product by its id with its type and brand
        public ProductWithTypeAndBrand(int id) : base(p => p.Id == id)
        {
            AddInclude(p => p.ProductTypes);
            AddInclude(p => p.ProductBrands);
        }
    }
}
