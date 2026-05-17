using ECommerce.Domain.Entities.ProductModule;
using ECommerce.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Services.Specifictons.ProductSpecifictions
{
    internal static class  ProductSpecifictionHelper
    {
        public static Expression<Func<Product,bool>> GetCriteria (ProductQueryParam queryParam)
        {
            return (P => (!queryParam.brandId.HasValue || P.ProductBrandId == queryParam.brandId.Value)
            && (!queryParam.typeId.HasValue || P.ProductTypeId == queryParam.typeId.Value)
            && (string.IsNullOrEmpty(queryParam.search) || P.Name.ToLower().Contains(queryParam.search.ToLower())));
        }
    }
}
