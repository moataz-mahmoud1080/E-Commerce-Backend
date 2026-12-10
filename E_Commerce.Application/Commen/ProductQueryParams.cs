using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Commen
{
    public class ProductQueryParams
    {
        public int? BrandId { get; set; }
        public int? TypeId { get; set; }
        public string? SearchValue { get; set; }
        public ProuductSortingOptions Sort { get; set; }

        public int PageIndex { get; set; } =1;
        private int pageSize= DefultPageSize;
        private const int maxPageSize = 10;
        private const int DefultPageSize = 5;
        public int PageSize
        {
            get => pageSize; 
            set => pageSize = value > maxPageSize ? maxPageSize : (value < 1 ?  DefultPageSize : value);
        }
        

    }
}
