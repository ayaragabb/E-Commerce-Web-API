using AutoMapper;
using ECommerce.Domain.Entities.OrderModule;
using ECommerce.Service.MappingProfiles;
using ECommerce.Shared.DTO.AddressDTO;
using ECommerce.Shared.DTO.OrderDTO;
using ECommerce.Shared.DTOs.OrderDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Services.MapperProfile
{
    public class OrderProfile:Profile
    {
        public OrderProfile()
        {
            CreateMap<OrderAddressDTO, OrderAddress>().ReverseMap();

            CreateMap<Order, OrderToReturnDTO>()
             .ForMember(dest => dest.DeliveryMethod, opt => opt.MapFrom(src => src.DeliveryMethod.ShortName));

            CreateMap<OrderItems, OrderItemDTO>()
                .ForMember(D => D.ProductName, O => O.MapFrom(S => S.Product.ProductName))
                .ForMember(D => D.PictureUrl, O => O.MapFrom<OrderItemPictureUrlResolver>());



            CreateMap<DeliveryMethod, DeliveryMethodDTO>();
        }
    }
}
