using E.Commerce.Shared.DTOs.BasketDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Shared.DTOs.BaasketDTOs
{
    public record BasketDTO(
        string Id = "",
        ICollection<BasketItemDTO>? Items = null,
        string? ClientSecret = null,
        string? PaymentIntentId = null,
        int? DeliveryMethodId = null,
        decimal? ShippingPrice = null,
        decimal SubTotal = 0,
        decimal Total = 0
    )
    {
        public ICollection<BasketItemDTO> Items { get; init; } = Items ?? new List<BasketItemDTO>();
    }
}
