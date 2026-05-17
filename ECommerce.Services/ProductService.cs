using AutoMapper;
using Ecommerce.Services.Abstraction;
using ECommerce.Domain.Contract;
using ECommerce.Domain.Entities.ProductModule;
using ECommerce.Services.Exceptions;
using ECommerce.Services.Specifictons.ProductSpecifictions;
using ECommerce.Shared;
using ECommerce.Shared.CommenResponses;
using ECommerce.Shared.DTO.ProductDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<IEnumerable<BrandDTO>> GetAllBrandsAsync()
        {
          var brands = await  _unitOfWork.GetRepository<ProductBrand,int> ().GetAllAsync();

            return _mapper.Map<IEnumerable<BrandDTO>>(brands);
        }

        
        public async Task<PagaintionResult<ProductDTO>> GetAllProductAsync(ProductQueryParam queryParam)
        {
         var Repo = _unitOfWork.GetRepository<Product, int>();

         var spec = new ProductWithTypeAndBrandSpecifiction(queryParam);
         var products = await Repo.GetAllAsync(spec);


         var productWithCountSpec = new ProductWithCountSpecifiction(queryParam);

         var TotalCount = await Repo.CountDataAsync(productWithCountSpec);
         var dataReturn= _mapper.Map<IEnumerable< Product>,IEnumerable< ProductDTO>>(products);
         var countData = dataReturn.Count();

            return new PagaintionResult<ProductDTO>(countData, queryParam.PageIndex,TotalCount,dataReturn);
        }

        public async Task<IEnumerable<TypeDTO>> GetAllTypesAsync()
        {
            var typs = await _unitOfWork.GetRepository<ProductType,int>().GetAllAsync();

          return  _mapper.Map<IEnumerable<ProductType>, IEnumerable<TypeDTO>>(typs); 
        }

        public async Task<Result<ProductDTO>> GetProductByIdAsync(int id)
        {
            var spec = new ProductWithTypeAndBrandSpecifiction(id);
           var product =await _unitOfWork.GetRepository<Product,int>().GetByIdAsync(spec);

            if (product is null)
                
              return  Erorr.NotFound("Product Not Found", $"Product With {id} is Not Found");
          return  _mapper.Map<ProductDTO>(product);
        }
    }
}
