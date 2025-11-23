using E.Commerce.Services.Abstraction;
using E.Commerce.Shared;
using E.Commerce.Shared.DTOs.ProducDTOs;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace E.Commerce.Presentation.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class ProductController : ControllerBase
    {
        #region Fields
        private readonly IProductService _productService;
        #endregion

        #region Constructor
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }
        #endregion

        #region Get All Products
        /// <summary>
        /// Get all products
        /// GET: BaseUrl/api/Products
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<PaginatedResult<ProductDTO>>> GetProducts([FromQuery]ProductQueryParams queryParams) 
        {
            var products = await _productService.GetAllProductsAsync(queryParams);
            return Ok(products);
        }
        #endregion

        #region Get Product By Id
        /// <summary>
        /// Get product by ID
        /// GET: BaseUrl/api/Products/{id}
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDTO>> GetProduct(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            return Ok(product);
        }
        #endregion

        #region Get All Brands
        /// <summary>
        /// Get all product brands
        /// GET: BaseUrl/api/Products/Brands
        /// </summary>
        [HttpGet("brands")]
        public async Task<ActionResult<IEnumerable<BrandDTO>>> GetAllBrands()
        {
            var brands = await _productService.GetAllBrandsAsync();
            return Ok(brands);
        }
        #endregion

        #region Get All Types
        /// <summary>
        /// Get all product types
        /// GET: BaseUrl/api/Products/Types
        /// </summary>
        [HttpGet("types")]
        public async Task<ActionResult<IEnumerable<TypeDTO>>> GetAllTypes()
        {
            var types = await _productService.GetAllTypesAsync();
            return Ok(types);
        }
        #endregion
    }
}
