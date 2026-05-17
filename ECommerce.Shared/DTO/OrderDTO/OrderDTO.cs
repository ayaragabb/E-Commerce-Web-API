using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Shared.DTO.OrderDTO
{
    public record OrderDTO
    {
        public int DeliveryMethodId { get; init; }

        public string BasketId { get; init; }

       public OrderAddressDTO ShipToAddress { get; init; }
    }
}
