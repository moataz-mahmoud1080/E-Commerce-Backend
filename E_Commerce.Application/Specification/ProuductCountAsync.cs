using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Application.Commen;
using E_Commerce.Domain.Entities.Product;

namespace E_Commerce.Application.Specification
{
    internal class ProuductCountAsync : BaseSpecification<Product, int>
    {
        // This constructor is used to get all products with their types and brands
        public ProuductCountAsync(ProductQueryParams queryParams) : base(p =>
                (!queryParams.BrandId.HasValue || p.BrandId == queryParams.BrandId.Value)
                &&
                (!queryParams.TypeId.HasValue || p.TypeId == queryParams.TypeId.Value)
                  &&
                (string.IsNullOrEmpty(queryParams.SearchValue) || p.Name.ToLower().Contains(queryParams.SearchValue.ToLower())))
        {


        }
    }
}
