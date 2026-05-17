using AutoMapper;
using ECommerce.Domain.Entities.ProductModule;
using ECommerce.Services.MapperProfile;
using ECommerce.Shared.DTO.ProductDTO;

namespace Ecommerce.API.MapperProfile
{
    public class ProductProfile:Profile
    {
        public ProductProfile()
        { 
            CreateMap<ProductBrand,BrandDTO>();

            CreateMap<Product,ProductDTO>()
           .ForMember(dest=>dest.ProductBrand,opt=>opt.MapFrom(sur=>sur.ProductBrand.Name))
            .ForMember(dest=>dest.ProductType,opt=>opt.MapFrom(sur=>sur.ProductType.Name))
            .ForMember(dest=>dest.PictureUrl,opt=>opt.MapFrom<ProductPictureURLResolver>())
            ;

            CreateMap<ProductType, TypeDTO>();
        }
    }
}
