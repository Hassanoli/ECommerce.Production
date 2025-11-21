using E.Commerce.Domain.Entities.ProductModule;
using E.Commerce.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Services.Specifications
{
    public class ProductCountSpecification : BaseSpecifications<Product, int>
    {
        public ProductCountSpecification(ProductQueryParams queryParams)
            : base(ProdcutSpecificationHelper.GetProdcutCriteria(queryParams))
        {
             
        }
    }
}
