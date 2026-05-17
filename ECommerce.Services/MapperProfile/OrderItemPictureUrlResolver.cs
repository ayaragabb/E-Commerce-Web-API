using AutoMapper;
using ECommerce.Domain.Entities.OrderModule;
using ECommerce.Shared.DTOs.OrderDTOs;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Service.MappingProfiles
{
    public class OrderItemPictureUrlResolver : IValueResolver<OrderItems, OrderItemDTO, string>
    {
        private readonly IConfiguration _configuration;

        public OrderItemPictureUrlResolver(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string Resolve(OrderItems source, OrderItemDTO destination, string destMember, ResolutionContext context)
        {
          if(string.IsNullOrEmpty(source.Product.PictureUrl))
                return string.Empty;

          if(source.Product.PictureUrl.StartsWith("http")||source.Product.PictureUrl.StartsWith("https"))
                return source.Product.PictureUrl;

            var BaseUrl = _configuration.GetSection("URLs")["BaseUrl"];

            if(string.IsNullOrEmpty(BaseUrl))
                return string.Empty;

            return $"{BaseUrl}{source.Product.PictureUrl}";
        }

       
    }
}
