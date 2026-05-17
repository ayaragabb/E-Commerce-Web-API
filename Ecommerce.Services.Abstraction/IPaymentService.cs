using ECommerce.Shared.CommenResponses;
using ECommerce.Shared.DTO.BasketDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Services.Abstraction
{
    public interface IPaymentService
    {
        Task<Result<BasketDTO>> CreateOrUpdatePaymentIntentAsync(string basketId);

        Task UpdateOrderPaymentStatus(string request, string stripeSignature);
    }
}
