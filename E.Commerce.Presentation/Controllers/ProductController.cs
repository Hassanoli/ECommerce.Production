using E.Commerce.Presentation.Attributes;
using E.Commerce.Services.Abstraction;
using E.Commerce.Shared;
using E.Commerce.Shared.DTOs.ProducDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace E.Commerce.Presentation.Controllers
{
    public class ProductController : ApiBaseController
    {
        #region Fields
        // Product service dependency
        private readonly IProductService _productService;
        #endregion

        #region Constructor
        // Inject product service via constructor
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }
        #endregion

        #region Get All Products
        /// <summary>
        /// Retrieve all products with pagination, filtering, and sorting
        /// GET: BaseUrl/api/Products
        /// </summary>
        [Authorize]
        [HttpGet]
        [RedisCache(5)] // 5 minutes caching
        public async Task<ActionResult<PaginatedResult<ProductDTO>>> GetProducts([FromQuery] ProductQueryParams queryParams)
        {
            var products = await _productService.GetAllProductsAsync(queryParams);
            return Ok(products);
        }
        #endregion

        #region Get Product By Id
        /// <summary>
        /// Retrieve a product by its ID
        /// GET: BaseUrl/api/Products/{id}
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDTO>> GetProduct(int id)
        {
            #region Bad Logic For Exception Handler 
            /*
            try
            {
                var product = await _productService.GetProductByIdAsync(id);
                if (product == null) return NotFound("Product Not Found");
                return Ok(product);
            }
            catch (Exception ex)
            {
                switch (ex)
                {
                    case ArgumentException:
                        return BadRequest(ex.Message);
                    case InvalidOperationException:
                        return BadRequest("Invalid Operation");
                    case OutOfMemoryException:
                        return StatusCode(503, "Server is out of memory");
                    default:
                        return StatusCode(500, "Internal Server Error");
                }
            }
            */
            #endregion

            //throw new Exception();
            var product = await _productService.GetProductByIdAsync(id);
            #region Wrong Location To Handle 
            /*
            if (product is null)
            {
                return NotFound(new ProblemDetails()
                {
                    Title = "Product Not Found",
                    Detail = $"Product With Id {id} Not Found",
                    Status = StatusCodes.Status404NotFound
                });
            } 
            */
            #endregion
            return HandleResult<ProductDTO>(product);

        }
        #endregion

        #region Get All Brands
        /// <summary>
        /// Retrieve all product brands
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
        /// Retrieve all product types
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
