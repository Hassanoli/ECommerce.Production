using AutoMapper;
using E.Commerce.Domain.Entities.OrderModule;
using E.Commerce.Shared.DTOs.OrderDTOs;
using Microsoft.Extensions.Configuration;

namespace E.Commerce.Services.MappingProfiles
{
    public class OrderItemPictureUrlResolver
        : IValueResolver<OrderItem, OrderItemDTO, string>
    {
        #region Fields

        private readonly IConfiguration configuration;

        #endregion

        #region Constructor

        public OrderItemPictureUrlResolver(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        #endregion

        #region Resolver Logic

        public string Resolve(
            OrderItem source,
            OrderItemDTO destination,
            string destMember,
            ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.ProductItemOrdered.PictureUrl))
                return string.Empty;

            if (source.ProductItemOrdered.PictureUrl.StartsWith("http"))
                return source.ProductItemOrdered.PictureUrl;

            var BaseUrl = configuration.GetSection("URLs")["BaseUrl"];

            if (string.IsNullOrEmpty(BaseUrl))
                return string.Empty;

            return $"{BaseUrl}{source.ProductItemOrdered.PictureUrl}";
        }

        #endregion
    }
}
