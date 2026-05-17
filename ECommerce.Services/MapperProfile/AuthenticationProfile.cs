using AutoMapper;
using ECommerce.Domain.Entities.IdentityModule;
using ECommerce.Shared.DTO.AddressDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Services.MapperProfile
{
    public class AuthenticationProfile:Profile
    {
        public AuthenticationProfile() 
        {
            CreateMap<Address,AddressDTO>().ReverseMap();
        }
    }
}
