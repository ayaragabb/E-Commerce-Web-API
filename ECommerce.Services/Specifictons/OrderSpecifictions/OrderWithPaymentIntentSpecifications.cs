using ECommerce.Domain.Entities.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Services.Specifictons.OrderSpecifictions
{
    public class OrderWithPaymentIntentSpecifications : BaseSpcifiction<Order,Guid>
    {
        public OrderWithPaymentIntentSpecifications(string PaymentIntentId) : base(O => O.PaymentIntentId == PaymentIntentId)
        {

        }
    }
}
