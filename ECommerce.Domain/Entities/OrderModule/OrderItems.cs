using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ECommerce.Domain.Entities.OrderModule
{
    public class OrderItems:BaseEntity<int>
    {
        public decimal Price { get; set; }

        public int Quntity { get; set; }

        
        public ProductOrderItems Product { get; set; } = default!;

    }
}
