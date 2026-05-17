using ECommerce.Domain.Entities.ProductModule;
using ECommerce.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Services.Specifictons.ProductSpecifictions
{
    internal class ProductWithTypeAndBrandSpecifiction:BaseSpcifiction<Product,int>
    {
        public ProductWithTypeAndBrandSpecifiction(ProductQueryParam queryParam)
           :base(ProductSpecifictionHelper.GetCriteria(queryParam))

        {
            AddInclude(P=>P.ProductType);

            AddInclude(P=>P.ProductBrand);

            switch (queryParam.sort)
            {
                case ProductOrderOptions.NameAsc:
                    AddOrderBy(P => P.Name);
                    break;

                case ProductOrderOptions.NameDesc:
                    AddOrderByDescending(P => P.Name);
                    break;

                case ProductOrderOptions.PriceAsc:
                    AddOrderBy(P => P.Price);
                    break;

                case ProductOrderOptions.PriceDesc:
                    AddOrderByDescending(P => P.Price);
                    break;

                default:
                    AddOrderBy(P => P.Id);
                    break;


            }

            ApplyPagaintion(queryParam.Pagesize, queryParam.PageIndex);
        }

        public ProductWithTypeAndBrandSpecifiction(int id):base(X=>X.Id==id)
        {
            AddInclude(P => P.ProductType);

            AddInclude(P => P.ProductBrand);
        }
    }
}
