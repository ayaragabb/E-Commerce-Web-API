using AutoMapper;
using Ecommerce.Services.Abstraction;
using ECommerce.Domain.Contract;
using ECommerce.Domain.Entities.IdentityModule;
using ECommerce.Shared.CommenResponses;
using ECommerce.Shared.DTO.AddressDTO;
using ECommerce.Shared.DTO.IdentityDTO;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<ApplactionUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;

        public AuthenticationService(UserManager<ApplactionUser> userManager , IConfiguration configuration,IMapper mapper)
        {
            _userManager = userManager;
            _configuration = configuration;
            _mapper = mapper;
        }

        public async Task<bool> CheckEmailAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);

            return user != null;
        }

        public async Task<Result<AddressDTO>> GetAddressAsync(string email)
        {
            var user = await _userManager.Users.Include(X=>X.Address).FirstOrDefaultAsync(E=>E.Email==email);

            if(user is null)
            {
                return Erorr.NotFound($"User With this Email {email} is NotFound");
            }


            return _mapper.Map<AddressDTO>(user.Address);
        }

        public async Task<Result<UserDTO>> GetUserByEmailAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if(user is null)
            {
                return Erorr.NotFound($"User with this Email:{email} is NotFound ");
            }

            return new UserDTO(user.Email!,user.DisplayName,await CreateJWTTokenAsync(user));
        }

        public async Task<Result<UserDTO>> loginAsync(LoginDTO loginDTO)
        {
            var user = await _userManager.FindByEmailAsync(loginDTO.Email);
            
            if (user is null)
                return Erorr.InvaledCredintals("User.InvalidCredintals");
            var isPassword = await _userManager.CheckPasswordAsync(user, loginDTO.Password);

            if (!isPassword)
                return Erorr.InvaledCredintals("User.InvalidCredintals");

            var token = await CreateJWTTokenAsync(user);
            return new UserDTO(user.Email!, user.DisplayName, token);
        }

        public async Task<Result<UserDTO>> RegisterAsync(RegisterDTO registerDTO)
        {
            var user = new ApplactionUser
            {
                Email = registerDTO.Email,
                DisplayName = registerDTO.DisplayName,
                PhoneNumber = registerDTO.PhoneNumber,
                UserName = registerDTO.UserName,
            };

            var IdentityResult = await _userManager.CreateAsync(user, registerDTO.Password);

            if (IdentityResult.Succeeded)
            {
                var token = await CreateJWTTokenAsync(user);

                return new UserDTO(user.Email, user.DisplayName, token);
            }
               

            return IdentityResult.Errors.Select(E => Erorr.Validation(E.Code, E.Description)).ToList();
        }

        public async Task<Result<AddressDTO>> UpdateUserAddressAsync(string email, AddressDTO addressDTO)
        {
            var user = await _userManager.Users.Include(X => X.Address).FirstOrDefaultAsync(X => X.Email == email);

            if (user is null)
            {
                return Erorr.NotFound($"User With this Email {email} is NotFound");
            }

            if (user.Address is not null)
            {
               user.Address.FirstName = addressDTO.FirstName;
               user.Address.LastName = addressDTO.LastName;
               user.Address.country = addressDTO.country;
               user.Address.City = addressDTO.City;
               user.Address.Street = addressDTO.Street;
            }

            else
            {
              user.Address =  _mapper.Map<Address>(addressDTO);
            }

            var result = await _userManager.UpdateAsync(user);

            return _mapper.Map<AddressDTO>(user.Address);
        }


        private async Task<string> CreateJWTTokenAsync(ApplactionUser user)
        {
            // Token [issuer - audiences - claims - expires - signingCradential]

            var claims = new List<Claim>()
            {
                new Claim(JwtRegisteredClaimNames.Email, user.Email!),
                new Claim(JwtRegisteredClaimNames.Name, user.DisplayName),
             

            };

            var roles = await _userManager.GetRolesAsync(user);

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var secretKey =_configuration["JWTOptions:SecretKey"]!;

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

            var cre = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);



            var token = new JwtSecurityToken
                (
                issuer: _configuration["JWTOptions:Issuer"],
                audience: _configuration["JWTOptions:Audience"],
                expires: DateTime.UtcNow.AddHours(1),
                claims: claims,
                signingCredentials:cre
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        
    }

 
}
