using AutoMapper;
using E.Commerce.Domain.Entities.ProductModule;
using E.Commerce.Shared.DTOs.ProducDTOs;
using Microsoft.Extensions.Configuration;

namespace E.Commerce.Services.MappingProfiles
{
    public class ProductPictureUrlResolver
        : IValueResolver<Product, ProductDTO, string>
    {
        #region Fields

        private readonly IConfiguration _configuration;

        #endregion

        #region Constructor

        public ProductPictureUrlResolver(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        #endregion

        #region Resolver Logic

        public string Resolve(
            Product source,
            ProductDTO destination,
            string destMember,
            ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.PictureUrl))
                return string.Empty;

            if (source.PictureUrl.StartsWith("http"))
                return source.PictureUrl;

            var BaseUrl = _configuration.GetSection("URLs")["BaseUrl"];

            if (string.IsNullOrEmpty(BaseUrl))
                return string.Empty;

            return $"{BaseUrl}{source.PictureUrl}";
        }

        #endregion
    }
}
