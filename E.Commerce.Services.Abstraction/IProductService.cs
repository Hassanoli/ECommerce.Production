using E.Commerce.Shared;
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
        //Get All Products Return IEnumerable Of Products Data Which Will be {Id , Name, Description , PictureUrl , Price , ProductBrand, ProductType} 
        Task<PaginatedResult<ProductDTO>> GetAllProductsAsync(ProductQueryParams queryParams);
        //Get Product By Id Return Product Data Which Will be {Id , Name, Description , PictureUrl , Price , ProductBrand, ProductType}  
        Task<ProductDTO> GetProductByIdAsync(int id);
        //Get All Brands Return IEnumerable Of Brands Data Which Will be {Id , Name}
        Task<IEnumerable<BrandDTO>> GetAllBrandsAsync();
        //Get All Types Return IEnumerable Of Types Data Which Will be {Id , Name}
        Task<IEnumerable<TypeDTO>> GetAllTypesAsync();
    }

}

