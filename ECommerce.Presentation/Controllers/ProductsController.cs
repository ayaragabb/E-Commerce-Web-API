using Ecommerce.Services.Abstraction;
using ECommerce.Presentation.Attributes;
using ECommerce.Shared;
using ECommerce.Shared.DTO.ProductDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Presentation.Controllers
{
 
    public class ProductsController:ApiBaseController
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        //Get/Baseurl/Products

        [HttpGet]
       // [Authorize(Roles ="SuperAdmin")] // allow only users who have vaild token
        [RedisCach]
        public async Task<ActionResult<PagaintionResult<ProductDTO>>> GetAllProducts ([FromQuery] ProductQueryParam queryParam) 
        {
            var products =await _productService.GetAllProductAsync(queryParam);
            return Ok(products);
        }

        //Get:BaseUrl/Api/Products/Brands
        [HttpGet ("Brands")]
        public async Task<ActionResult<IEnumerable<BrandDTO>>> GetAllBrand()
        {
            var brands =await _productService.GetAllBrandsAsync();

            return Ok(brands);
        }
       
        //Get:BaseUrl/Api/Products/1
        [HttpGet ("{id}")]
        public async Task<ActionResult<ProductDTO>> GetProduct (int id)
        {
           
            var result = await _productService.GetProductByIdAsync(id);

            
            return HandleResult<ProductDTO>(result);
        }

        //Get:BaseUrl/Api/products/Types 
        [HttpGet ("Types")]
        public async Task<ActionResult<IEnumerable<TypeDTO>>> GetAllTypes()
        {
            var types =await _productService.GetAllTypesAsync();

            return Ok(types);
        }
    }
}
