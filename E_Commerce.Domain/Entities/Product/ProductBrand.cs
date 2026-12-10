using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Domain.Commen;

namespace E_Commerce.Domain.Entities.Product
{
    public class ProductBrand :BaseEntity<int>
    {
        public string Name { get; set; } = default!;
    }
}
