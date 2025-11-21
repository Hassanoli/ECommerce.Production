using E.Commerce.Domain.Entities.ProductModule;
using E.Commerce.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Services.Specifications
{
    internal class ProductWithTypeAndBrandSpecification : BaseSpecifications<Product, int>
    {
        #region Constructor_ById
        public ProductWithTypeAndBrandSpecification(int id)
            : base(P => P.Id == id)
        {
            AddInclude(Product => Product.ProductType);
            AddInclude(Product => Product.ProductBrand);
        }
        #endregion

        #region Constructor_ByQueryParams
        public ProductWithTypeAndBrandSpecification(ProductQueryParams queryParams)
            : base(ProdcutSpecificationHelper.GetProdcutCriteria(queryParams))
        
        {
            AddInclude(Product => Product.ProductType);
            AddInclude(Product => Product.ProductBrand);

            switch (queryParams.Sort)
            {
                case ProductSortingOptions.NameAsc:
                    AddOrderBy(P => P.Name);            // A → Z
                    break;

                case ProductSortingOptions.NameDesc:
                    AddOrderByDescending(P => P.Name);  // Z → A
                    break;

                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(P => P.Price);           // Low → High
                    break;

                case ProductSortingOptions.PriceDesc:
                    AddOrderByDescending(P => P.Price); // High → Low
                    break;

                default:
                    AddOrderBy(P => P.Id);              // Default → by Id
                    break;
            }

            ApplyPagination(queryParams.PageSize,queryParams.PageIndex);

        }
        #endregion
    }
}
    