using ECommerce.Domain.Entities.ProductModule;
using ECommerce.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Services.Specifictons.ProductSpecifictions
{
    internal class ProductWithCountSpecifiction:BaseSpcifiction<Product,int>
    {
        public ProductWithCountSpecifiction(ProductQueryParam queryParam) : base(ProductSpecifictionHelper.GetCriteria(queryParam))


        { }
    }
}
