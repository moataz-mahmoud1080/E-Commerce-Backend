using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Domain.Entities.Product;

namespace E_Commerce.Application.Profiles
{
    public class ProductProfile :Profile
    {
        public ProductProfile()
        {
            CreateMap<Product , ProductDto>()
                .ForMember(o=>o.ProductType , o=>o.MapFrom(s=>s.ProductTypes.Name))
                .ForMember(o=>o.ProductBrand , o=>o.MapFrom(s=>s.ProductBrands.Name))
                .ForMember(o=>o.PictureUrl , o=>o.MapFrom<PictureUrlResolver>());

            CreateMap<ProductBrand , BrandDto>();
            CreateMap<ProductType , TypeDto>();
            // CreateMap<Source, Destination>();
        }
    }
}
