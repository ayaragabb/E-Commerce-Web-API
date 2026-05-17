using AutoMapper;
using Ecommerce.Services.Abstraction;
using ECommerce.Domain.Contract;
using ECommerce.Domain.Entities.BasketModule;
using ECommerce.Services.Exceptions;
using ECommerce.Shared.DTO.BasketDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Services
{
    public class BasketService : IBasketService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _mapper;

        public BasketService(IBasketRepository basketRepository,IMapper mapper)
        {
            _basketRepository = basketRepository;
            _mapper = mapper;
        }
        public async Task<BasketDTO> CreateOrUpdateBasketAsync(BasketDTO createOrUpdateBasket)
        {
            var customerBasket = _mapper.Map<CustomerBasket>(createOrUpdateBasket);

           var createOrUpdate =   await _basketRepository.CreateOrUpdateBasketAsync(customerBasket);

            return _mapper.Map<BasketDTO>(createOrUpdate);//erorr
        }

        public Task<bool> DeleteBasketAsync(string basketId)=> _basketRepository.DeleteBasketAsync(basketId);
     

        public async Task<BasketDTO> GetBasketAsync(string basketid)
        {
           var basket = await _basketRepository.GetBasketAsync(basketid);

            if(basket is null)
                throw new BasketNotFoundException(basketid);

            return _mapper.Map<BasketDTO>(basket);
        }
    }
}
