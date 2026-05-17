using AutoMapper;
using Ecommerce.Services.Abstraction;
using ECommerce.Domain.Contract;
using ECommerce.Domain.Entities.BasketModule;
using ECommerce.Domain.Entities.OrderModule;
using ECommerce.Domain.Entities.ProductModule;
using ECommerce.Services.Specifictons.OrderSpecifictions;
using ECommerce.Shared.CommenResponses;
using ECommerce.Shared.DTO.OrderDTO;
using ECommerce.Shared.DTOs.OrderDTOs;
using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Model;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Product = ECommerce.Domain.Entities.ProductModule.Product;

namespace ECommerce.Services
{
    public class OrderService : IOrderService
    {
        private readonly IMapper _mapper;
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IMapper mapper ,IBasketRepository basketRepository,IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
        }

       

        public async Task<Result<OrderToReturnDTO>> CreateOrderAsync(OrderDTO orderDTO, string email)
        {
            // Maps the provided shipping address to the order address entity.
            var orderAdress = _mapper.Map<OrderAddressDTO,OrderAddress>(orderDTO.ShipToAddress);
      //Retrieves the basket and validates its existence.
      var basket = await _basketRepository.GetBasketAsync(orderDTO.BasketId);
            if(basket is null)
            {
                return Erorr.NotFound($"The Basket With this Id {orderDTO.BasketId}is NotFound");
            }

            if (basket.PaymentIntentId is null)
            {
                return Erorr.Validation("PaymentIntent Not Found");
            }
            //Creates a list of order items by fetching product details from the database and validating each product.
            List<OrderItems> orderItems = new List<OrderItems>();
            foreach (var item in basket.Items)
            {
                var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(item.Id);

                if (product is null)
                {
                    return Erorr.NotFound($"The Product With {item.Id} is Not Found");
                }

                orderItems.Add(CreateOrderItem(item, product));
            }

            //Retrieves the selected delivery method and validates its existence.

            var deliverMethod= await _unitOfWork.GetRepository<DeliveryMethod,int>()
                .GetByIdAsync(orderDTO.DeliveryMethodId);
           if(deliverMethod is null)
            {
                return Erorr.NotFound($"The Deliver Method With this Is {orderDTO.DeliveryMethodId} is Not Found");
            }
            //Calculates the subtotal of the order based on the items and their quantities.
            var subTotal = orderItems.Sum(x=>x.Price*x.Quntity);

            var orderSpec = new OrderWithPaymentIntentSpecifications(basket.PaymentIntentId);

            var orderExistsWithThisPaymentIntent = await _unitOfWork.GetRepository<Order, Guid>()
                .GetByIdAsync(orderSpec);

            if (orderExistsWithThisPaymentIntent is not null)
                _unitOfWork.GetRepository<Order, Guid>().Delete(orderExistsWithThisPaymentIntent);

            //Creates a new Order with all relevant details.

            var order = new Order()
            {
                UserEmail = email,
                SubTotal = subTotal,
                Items = orderItems,
                PaymentIntentId=basket.PaymentIntentId,
                Address = orderAdress,
                DeliveryMethod = deliverMethod,
            };

            await _unitOfWork.GetRepository<Order, Guid>().Add(order); // data sill local

            bool result =await _unitOfWork.SaveChangesAsync()>0;

            if (!result)
            {
                return Erorr.Faliure("Order Faliure");
            }
            //Returns a DTO containing the full order details to the client, including Id[OrderId], UserEmail, items[ProductName, PictureUrl, Price, Quantity], address, delivery method[ShortName], order status, OrderDate, subtotal, and total price
            return _mapper.Map<OrderToReturnDTO>(order);
        }

      
        private OrderItems CreateOrderItem(BasketItems item, Product product)
        {
            return new OrderItems()
            {
                Product = new ProductOrderItems()
                {

                    ProductId = product.Id,

                    PictureUrl = product.PictureUrl,

                    ProductName = product.Name,

                },

                Price = product.Price,

                Quntity = item.Quntity
            };
        }

        public async Task<Result<IEnumerable<DeliveryMethodDTO>>> GetDeliveryMethodAsync()
        {
            var deliveryMethods = await _unitOfWork.GetRepository<DeliveryMethod,int>().GetAllAsync();
            

            if (!deliveryMethods.Any()) return Erorr.NotFound("DeliveryMethod NotFound", "No DeliveryMethods Found");

            var data = _mapper.Map<IEnumerable<DeliveryMethod>, IEnumerable<DeliveryMethodDTO>>(deliveryMethods);

            if (data is null) return Erorr.NotFound("DeliveryMethod NotFound", "No DeliveryMethods Found");

            return Result<IEnumerable<DeliveryMethodDTO>>.Ok(data);
        }

        public async Task<Result<IEnumerable<OrderToReturnDTO>>> GetAllOrderAsync(string email)
        {
            var orderSpec = new OrderSpecifictions(email);
            var orders = await _unitOfWork.GetRepository<Order, Guid>().GetAllAsync(orderSpec);
            
            if (!orders.Any()) return Erorr.NotFound("Order NotFound", $"No Orders Found For The User With Email:{email}");

            var data = _mapper.Map<IEnumerable<Order>, IEnumerable<OrderToReturnDTO>>(orders);
            return Result<IEnumerable<OrderToReturnDTO>>.Ok(data);
        }

        public async Task<Result<OrderToReturnDTO>> GetOrderAsync(Guid id, string email)
        {
            var orderSpec = new OrderSpecifictions(id, email);

            var order = await _unitOfWork.GetRepository<Order,Guid>().GetByIdAsync(orderSpec);

            if (order == null) return Erorr.NotFound("Order NotFound", $"No Order Found With Id :{id} For The User With Email :{email}");

            var Data = _mapper.Map<Order, OrderToReturnDTO>(order);

            return Result<OrderToReturnDTO>.Ok(Data);
        }
    }
}
