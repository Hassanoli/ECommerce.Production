using AutoMapper;
using E.Commerce.Domain.Contracts;
using E.Commerce.Domain.Entities.ProductModule;
using E.Commerce.Services.Abstraction;
using E.Commerce.Services.Exceptions;
using E.Commerce.Services.Specifications;
using E.Commerce.Shared;
using E.Commerce.Shared.CommonResult;
using E.Commerce.Shared.DTOs.ProducDTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace E.Commerce.Services
{
    public class ProductService : IProductService
    {
        #region Fields

        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        #endregion

        #region Constructor

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        #endregion

        #region Get All Brands

        public async Task<IEnumerable<BrandDTO>> GetAllBrandsAsync()
        {
            var brands = await _unitOfWork
                .GetRepository<ProductBrand, int>()
                .GetAllAsync();

            return _mapper.Map<IEnumerable<BrandDTO>>(brands);
        }

        #endregion

        #region Get All Products (With Pagination + Specifications)

        public async Task<PaginatedResult<ProductDTO>> GetAllProductsAsync(ProductQueryParams queryParams)
        {
            var Repo = _unitOfWork.GetRepository<Product, int>();

            var spec = new ProductWithTypeAndBrandSpecification(queryParams);

            var products = await Repo
                .GetAllAsync(spec);

            var mappedProducts = _mapper.Map<IEnumerable<ProductDTO>>(products);
            var countOfReturnedData = mappedProducts.Count();

            var countSpec = new ProductCountSpecification(queryParams);
            var totalCount = await Repo
                .CountAsync(countSpec);

            return new PaginatedResult<ProductDTO>(
                queryParams.PageIndex,
                countOfReturnedData,
                totalCount,
                mappedProducts
            );
        }

        #endregion

        #region Get All Types

        public async Task<IEnumerable<TypeDTO>> GetAllTypesAsync()
        {
            var types = await _unitOfWork
                .GetRepository<ProductType, int>()
                .GetAllAsync();

            return _mapper.Map<IEnumerable<TypeDTO>>(types);
        }

        #endregion

        #region Get Product by ID (With Specification)

        public async Task<Result<ProductDTO>> GetProductByIdAsync(int id)
        {
            var spec = new ProductWithTypeAndBrandSpecification(id);

            var product = await _unitOfWork
                .GetRepository<Product, int>()
                .GetByIdAsync(spec);
            if (product == null)
                return Error.NotFound("Product.NotFound" , $"Product With Id {id} Is Not Found");

            return _mapper.Map<ProductDTO>(product);

        }

        #endregion
    }
}
