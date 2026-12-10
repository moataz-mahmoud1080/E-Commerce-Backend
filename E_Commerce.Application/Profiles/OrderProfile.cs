using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using E_Commerce.Application.DTOs.Identitys;
using E_Commerce.Application.DTOs.Order;
using E_Commerce.Domain.Entities.Order;

namespace E_Commerce.Application.Profiles
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<AddressDto,OrderAddress>().ReverseMap();
            CreateMap<Order, OrderReturnDto>()
                .ForMember(o => o.DelivaryMethod, o => o.MapFrom(s => s.DeliveryMethod.ShortName))
                .ForMember(o => o.DelivaryMethodCost, o => o.MapFrom(s => s.DeliveryMethod.Cost));

            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(o => o.ProductId, o => o.MapFrom(s => s.Product.ProductId))
                .ForMember(o => o.ProducName, o => o.MapFrom(s => s.Product.ProductName))
                .ForMember(o => o.PictureUrl, o => o.MapFrom<OrderItemPictureUrlResolver>());

            CreateMap<DeliveryMethod, DeliveryMethodDto>();

        }
    }
}
