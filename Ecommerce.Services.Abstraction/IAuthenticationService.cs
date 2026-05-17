using ECommerce.Shared.CommenResponses;
using ECommerce.Shared.DTO.AddressDTO;
using ECommerce.Shared.DTO.IdentityDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Services.Abstraction
{
    public interface IAuthenticationService
    {
        // login
        //Email , password =>Token , DisplayName ,Email
        Task<Result<UserDTO>> loginAsync(LoginDTO loginDTO);

        //Register
        //Email,password , DisplayName , userName , PhoneNumber => token , DisplayName,Email

        Task<Result<UserDTO>> RegisterAsync (RegisterDTO registerDTO);

        //check  email exist
        // take email

        Task<bool> CheckEmailAsync (string email);

        // get current user by email
        // take email => get user if exist else retuen notfound

        Task<Result<UserDTO>> GetUserByEmailAsync (string email);

        Task<Result<AddressDTO>> GetAddressAsync(string email);

        Task<Result<AddressDTO>> UpdateUserAddressAsync(string email , AddressDTO addressDTO);

    }
}
