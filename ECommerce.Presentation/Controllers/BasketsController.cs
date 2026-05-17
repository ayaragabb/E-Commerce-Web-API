using Ecommerce.Services.Abstraction;
using ECommerce.Shared.DTO.BasketDTO;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Presentation.Controllers
{
    [ApiController]

    [Route("api/[Controller]")]
    public class BasketsController : ControllerBase
    {
        private readonly IBasketService _basketService;

        public BasketsController(IBasketService basketService)
        {
            _basketService = basketService;
        }

        //Get:BaseUrl/Basket/?={id}

        [HttpGet]

        public async Task<ActionResult<BasketDTO>> GetBasket(string basketId)
        {
            var basket = await _basketService.GetBasketAsync(basketId);

            return Ok(basket);
        }

        //Post:BaseUrl/basket

        [HttpPost]

        public async Task<ActionResult<BasketDTO>> CreateOrUpdateBasket( BasketDTO basketDTO)
        {
            var baskey = await _basketService.CreateOrUpdateBasketAsync(basketDTO);

            return Ok(baskey);
        }

        //Delete:Url/basket/id

        [HttpDelete("{id}")]

        public async Task<ActionResult<bool>> DeleteBasket ([FromRoute] string id)
        {
          var isDelete = await  _basketService.DeleteBasketAsync(id);

            return Ok(isDelete);
        }
    }

}
