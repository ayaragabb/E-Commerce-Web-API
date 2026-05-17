using ECommerce.Shared.CommenResponses;
using ECommerce.Shared.DTO.OrderDTO;
using ECommerce.Shared.DTOs.OrderDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Services.Abstraction
{
    public interface IOrderService
    {
        // create Order
        Task<Result<OrderToReturnDTO>> CreateOrderAsync (OrderDTO orderDTO , string email);

        // Get All DeliveryMethods

        Task<Result<IEnumerable< DeliveryMethodDTO>>> GetDeliveryMethodAsync();

        // get all Orders to Specific user

        Task<Result<IEnumerable<OrderToReturnDTO>>> GetAllOrderAsync(string email);

        Task<Result<OrderToReturnDTO>> GetOrderAsync(Guid id,string email);
    }
}
