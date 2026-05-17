using Ecommerce.Services.Abstraction;
using ECommerce.Shared.DTO.AddressDTO;
using ECommerce.Shared.DTO.IdentityDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Presentation.Controllers
{
    public class AuthenticationController:ApiBaseController
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }
        //login

        //baseUrl/api/Authentication/Login

        [HttpPost("Login")]
        public async Task<ActionResult<UserDTO>> Login (LoginDTO loginDTO)
        {
            var result = await _authenticationService.loginAsync(loginDTO);

            return HandleResult(result);
        }

        [HttpPost("Register")]
        public async Task<ActionResult<UserDTO>> Register (RegisterDTO registerDTO)
        {
            var result = await _authenticationService.RegisterAsync(registerDTO);

            return HandleResult(result);
        }

        [HttpGet( "emailExists")]

        public async Task<ActionResult<bool>> CheckEmail(string email)
        {
            var result = await _authenticationService.CheckEmailAsync(email);

            return Ok(result);
        }

        [Authorize]
        [HttpGet("CurrentUser")]

        public async Task<ActionResult<UserDTO>> GetCurrentUser ()
        {
            var email = GetEmailFromToken();

            var user = await _authenticationService.GetUserByEmailAsync(email!);

            return HandleResult(user);
        }

        [Authorize]
        [HttpGet("Address")]

        public async Task<ActionResult<AddressDTO>> GetAddress()
        {
            var email =  GetEmailFromToken ();
          var address =await  _authenticationService.GetAddressAsync(email);

            return HandleResult(address);
        }

        [Authorize]

        [HttpPut("Address")]
        public async Task<ActionResult<AddressDTO>> UpdateAddress (AddressDTO addressDTO)
        {
            var email = GetEmailFromToken();
           var address =await _authenticationService.UpdateUserAddressAsync(email, addressDTO);

            return HandleResult(address);
        }
    }
}
