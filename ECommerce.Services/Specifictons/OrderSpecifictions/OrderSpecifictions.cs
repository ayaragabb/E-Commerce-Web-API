using ECommerce.Domain.Entities.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Services.Specifictons.OrderSpecifictions
{
    public class OrderSpecifictions:BaseSpcifiction<Order,Guid>
    {
        public OrderSpecifictions(string email):base(c=>c.UserEmail==email)
        {
            AddInclude(x => x.DeliveryMethod);
            AddInclude(x=>x.Items);
            AddOrderByDescending(x=>x.OrderDate);
        }

        public OrderSpecifictions(Guid id,string email) : base(c => c.UserEmail == email && c.Id==id)
        {
            AddInclude(x => x.DeliveryMethod);
            AddInclude(x => x.Items);
           
        }
    }
}
