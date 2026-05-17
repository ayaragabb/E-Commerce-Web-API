using ECommerce.Shared.DTO.BasketDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Services.Abstraction
{
    public interface IBasketService
    {
        Task<BasketDTO> CreateOrUpdateBasketAsync(BasketDTO createOrUpdateBasket); 

        Task<BasketDTO> GetBasketAsync (string basketid);

        Task<bool> DeleteBasketAsync(string basketId);
    }
}
