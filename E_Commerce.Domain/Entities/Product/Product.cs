using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Domain.Commen;

namespace E_Commerce.Domain.Entities.Product
{
    public class Product : BaseEntity<int>
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string PictureUrl { get; set; } = default!;
        public decimal Price { get; set; }

        public ProductType ProductTypes { get; set; } =default!;
        public int TypeId { get; set; }

        public ProductBrand ProductBrands { get; set; } = default!;
        public int BrandId { get; set; }

    }
}
