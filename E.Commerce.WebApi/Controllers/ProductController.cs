using E.Commerce.WebApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E.Commerce.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        #region Get Product by Id
        // base url/api/product/{id}
        [HttpGet("{id}")]
        public ActionResult<Product> Get(int id)
        {
            return new Product { Id = id, Name = "Test" };
        }
        #endregion

        #region Get All Products
        // base url/api/product
        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetAll(string name)
        {
            return new List<Product>();
        }
        #endregion

        #region Add Product
        // base url/api/product
        [HttpPost]
        public ActionResult<Product> AddProduct(Product product)
        {
            return product;
        }
        #endregion

        #region Update Product
        // base url/api/product
        [HttpPut]
        public ActionResult<Product> UpdateProduct(Product product)
        {
            return product;
        }
        #endregion

        #region Delete Product
        // base url/api/product
        [HttpDelete]
        public ActionResult<Product> DeleteProduct(Product product)
        {
            return product;
        }
        #endregion
    }
}
