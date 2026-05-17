using ECommerce.Shared;
using ECommerce.Shared.CommenResponses;
using ECommerce.Shared.DTO.ProductDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Services.Abstraction
{
    public interface IProductService
    {
        Task<PagaintionResult<ProductDTO>> GetAllProductAsync(ProductQueryParam queryParam);

        Task<Result<ProductDTO>> GetProductByIdAsync(int id);


        Task<IEnumerable<BrandDTO>> GetAllBrandsAsync();

        Task<IEnumerable<TypeDTO>> GetAllTypesAsync();

    }
}
