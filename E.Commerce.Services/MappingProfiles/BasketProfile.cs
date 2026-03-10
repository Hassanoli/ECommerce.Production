using AutoMapper;
using E.Commerce.Domain.Entities.BasketModule;
using E.Commerce.Shared.DTOs.BaasketDTOs;
using E.Commerce.Shared.DTOs.BasketDTOs;

namespace E.Commerce.Services.MappingProfiles
{
    public class BasketProfile : Profile
    {
        public BasketProfile()
        {
            CreateMap<BasketItem, BasketItemDTO>().ReverseMap();

           
            CreateMap<BasketDTO, CustomerBasket>()
                .ForMember(d => d.clientSecert, o => o.MapFrom(s => s.ClientSecret))
                .ForMember(d => d.PaymnetIntentId, o => o.MapFrom(s => s.PaymentIntentId))
                .ForMember(d => d.DeliveryMethodId, o => o.MapFrom(s => s.DeliveryMethodId))
                .ForMember(d => d.ShippingPrice, o => o.MapFrom(s => s.ShippingPrice));


            CreateMap<CustomerBasket, BasketDTO>()
                .ForCtorParam(nameof(BasketDTO.ClientSecret),
                    o => o.MapFrom(s => s.clientSecert))
                .ForCtorParam(nameof(BasketDTO.PaymentIntentId),
                    o => o.MapFrom(s => s.PaymnetIntentId))
                .ForCtorParam(nameof(BasketDTO.Items),
                    o => o.MapFrom(s => s.Items))
                .ForCtorParam(nameof(BasketDTO.DeliveryMethodId),
                    o => o.MapFrom(s => s.DeliveryMethodId))
                .ForCtorParam(nameof(BasketDTO.ShippingPrice),
                    o => o.MapFrom(s => s.ShippingPrice))
                .ForCtorParam(nameof(BasketDTO.SubTotal),
                    o => o.MapFrom(s => s.Items.Sum(i => i.Price * i.Quantity)))
                .ForCtorParam(nameof(BasketDTO.Total),
                    o => o.MapFrom(s => s.Items.Sum(i => i.Price * i.Quantity) + (s.ShippingPrice ?? 0m)));
        }
    }
}
