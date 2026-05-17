using Ecommerce.Services.Abstraction;
using ECommerce.Shared.DTO.OrderDTO;
using ECommerce.Shared.DTOs.OrderDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Presentation.Controllers
{
    public class OrdersController : ApiBaseController
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [Authorize]

        [HttpPost]

       // Post/BaseUrl/api/oders
        public async Task<ActionResult<OrderToReturnDTO>> CreateOrder(OrderDTO orderDTO)
        {

            var order = await _orderService.CreateOrderAsync(orderDTO, GetEmailFromToken());

            return HandleResult(order);

        }
        //[HttpPost]
        //public IActionResult Test(OrderDTO orderDTO)
        //{
        //    return Ok();
        //}

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderToReturnDTO>>> GetOrders()
        {
            var orders = await _orderService.GetAllOrderAsync(GetEmailFromToken());

            return HandleResult(orders);
        }

        [Authorize]
        [HttpGet("{id:guid}")]

        public async Task<ActionResult<OrderToReturnDTO>> GetOrder(Guid id)
        {
            var order = await _orderService.GetOrderAsync(id, GetEmailFromToken());

            return HandleResult(order);
        }

        [AllowAnonymous]

        [HttpGet("deliveryMethods")]
        public async Task<ActionResult<IEnumerable<DeliveryMethodDTO>>> GetDeliveryMethod()
        {
            var result = await _orderService.GetDeliveryMethodAsync();

            return HandleResult(result);
        }
    }
}
