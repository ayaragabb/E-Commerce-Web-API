using AutoMapper;
using Ecommerce.Services.Abstraction;
using ECommerce.Domain.Contract;
using ECommerce.Domain.Entities.OrderModule;
using ECommerce.Services.Specifictons.OrderSpecifictions;
using ECommerce.Shared.CommenResponses;
using ECommerce.Shared.DTO.BasketDTO;
using Microsoft.Extensions.Configuration;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Product = ECommerce.Domain.Entities.ProductModule.Product;

namespace ECommerce.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;

        public PaymentService(IBasketRepository basketRepository, IUnitOfWork unitOfWork, IConfiguration configuration , IMapper mapper)
        {
            _basketRepository = basketRepository;
           _unitOfWork = unitOfWork;
            _configuration = configuration;
            _mapper = mapper;
        }
        public async Task<Result<BasketDTO>> CreateOrUpdatePaymentIntentAsync(string basketId)
        {
            var skey = _configuration["Stripe:SKey"];

            if (skey is null)
                return Erorr.Faliure("Falied To Obtain Secret Ket Value");

            StripeConfiguration.ApiKey = skey;

            //1-Retrieve The Basket By Its Id
            var basket = await _basketRepository.GetBasketAsync(basketId);
            if (basket == null)
                return Erorr.NotFound("Basket Not Found");

            //2-Validate Delivery Method Inside Basket 
            if (basket.DeliveryMethodId is null)
                return Erorr.Validation("Delivery Method Is Not Selected In The Basket");

            //3-Retrieve The Delivery Method Details From The DataBase
            var method = await _unitOfWork.GetRepository<DeliveryMethod, int>()
                .GetByIdAsync(basket.DeliveryMethodId.Value);

            if (method == null)
                return Erorr.NotFound("Delivery Method NotFound");

            basket.ShippingPrice = method.Price;


            foreach (var item in basket.Items)
            {
                var product = await _unitOfWork.GetRepository<Product,int>()
                    .GetByIdAsync(item.Id);

                if (product == null)
                    return Erorr.NotFound("Product Item Not Found ");

                item.ProductName = product.Name;
                item.PictureUrl = product.PictureUrl;
                item.Price = product.Price;
            }

            long amount = (long)(basket.Items.Sum(I => I.Quntity * I.Price) * 100);

            //4-Create Or Update Payment Intent With Stripe API

            var stripeService = new PaymentIntentService();
            if (basket.PaymentIntentId is null)//Create 
            {
                #region Integration With Exrenal Service
                //Integration With Any Exrenal Service
                //Download Stripe Nuget Package
                //Clooection Of Classes As DLL
                //Main Class To Interact With Stripe API [Create From It Object]
                //Use Service Inside The Main Object [Call Function ]
                #endregion

                var options = new PaymentIntentCreateOptions
                {
                    Amount = amount,
                    Currency = "USD",
                    PaymentMethodTypes = ["card"]
                };

                var paymentIntent = await stripeService.CreateAsync(options);


                basket.PaymentIntentId = paymentIntent.Id;
                basket.ClientSecret = paymentIntent.ClientSecret;

            }

            else //Update
            {
                var options = new PaymentIntentUpdateOptions
                {
                    Amount = amount,
                };

                await stripeService.UpdateAsync(basket.PaymentIntentId, options);
            }


            await _basketRepository.CreateOrUpdateBasketAsync(basket);

            return _mapper.Map<BasketDTO>(basket);


        }

        public async Task UpdateOrderPaymentStatus(string request, string stripeSignature)
        {
            var endPointSecret = _configuration["Stripe:EndpointSecret"];
            var stripeEvent = EventUtility.ConstructEvent(request, stripeSignature, endPointSecret);

            // Handle the event
            var paymentIntent = stripeEvent.Data.Object as PaymentIntent;

            var order = await _unitOfWork.GetRepository<Order, Guid>()
                .GetByIdAsync(new OrderWithPaymentIntentSpecifications(paymentIntent!.Id));
            if (stripeEvent.Type == EventTypes.PaymentIntentSucceeded)
            {
                order.Status = OrderStatus.PaymentReceived;

                _unitOfWork.GetRepository<Order, Guid>().Update(order);

                await _unitOfWork.SaveChangesAsync();
            }
            else if (stripeEvent.Type == EventTypes.PaymentIntentPaymentFailed)
            {
                order.Status = OrderStatus.PaymentFailed;
                _unitOfWork.GetRepository<Order, Guid>().Update(order);
                await _unitOfWork.SaveChangesAsync();
            }
            // ... handle other event types
            else
            {
                Console.WriteLine("Unhandled event type: {0}", stripeEvent.Type);
            }
        }
    
    }
    
}
