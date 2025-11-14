using AutoMapper;
using E.Commerce.Domain.Contracts;
using E.Commerce.Domain.Entities.ProductModule;
using E.Commerce.Services.Abstraction;
using E.Commerce.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Services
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
         var Brands = await _unitOfWork.GetRepository<ProductBrand ,int>().GetAllAsync();
            // ProductBrand => BrandDTO {Automatic Mapping}
            return _mapper.Map<IEnumerable<BrandDTO>>(Brands);

        }

        public async Task<IEnumerable<ProductDTO>> GetAllProductsAsync()
        {
          var products = await _unitOfWork.GetRepository<Product , int>().GetAllAsync();
           return _mapper.Map<IEnumerable<ProductDTO>>(products);
        }

        public async Task<IEnumerable<TypeDTO>> GetAllTypesAsync()
        {
           var Types = await _unitOfWork.GetRepository<ProductType , int>().GetAllAsync();
            return _mapper.Map<IEnumerable<TypeDTO>>(Types);
        }

        public async Task<ProductDTO> GetProductByIdAsync(int id)
        {
          var Product = await _unitOfWork.GetRepository<Product , int>().GetByIdAsync(id);
            return _mapper.Map<ProductDTO>(Product);
        }
    }
}
