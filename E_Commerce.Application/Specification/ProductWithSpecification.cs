using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Domain.Entities.Product;

namespace E_Commerce.Application.Specification
{
    internal class ProductWithSpecification : BaseSpecification<Product,int>
    {
        public ProductWithSpecification(HashSet<int> ProductIds):base(p=>ProductIds.Contains(p.Id))
        {
            
        }
    }
}
