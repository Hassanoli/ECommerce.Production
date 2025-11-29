using E.Commerce.Shared;
using E.Commerce.Shared.CommonResult;
using E.Commerce.Shared.DTOs.ProducDTOs;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Services.Abstraction
{
    public interface IProductService
    {
        #region Products

        // Get all products. Returns IEnumerable of ProductDTO with {Id, Name, Description, PictureUrl, Price, ProductBrand, ProductType}
        Task<PaginatedResult<ProductDTO>> GetAllProductsAsync(ProductQueryParams queryParams);

        // Get product by Id. Returns ProductDTO with {Id, Name, Description, PictureUrl, Price, ProductBrand, ProductType}
        Task<Result<ProductDTO>> GetProductByIdAsync(int id);

        #endregion

        #region Brands

        // Get all brands. Returns IEnumerable of BrandDTO with {Id, Name}
        Task<IEnumerable<BrandDTO>> GetAllBrandsAsync();

        #endregion

        #region Types

        // Get all types. Returns IEnumerable of TypeDTO with {Id, Name}
        Task<IEnumerable<TypeDTO>> GetAllTypesAsync();

        #endregion
    }
}
