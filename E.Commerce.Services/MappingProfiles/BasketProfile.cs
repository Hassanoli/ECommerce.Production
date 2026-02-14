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
                .ForMember(d => d.PaymnetIntentId, o => o.MapFrom(s => s.PaymentIntentId));

            
            CreateMap<CustomerBasket, BasketDTO>()
                .ForCtorParam(nameof(BasketDTO.ClientSecret),
                    o => o.MapFrom(s => s.clientSecert))
                .ForCtorParam(nameof(BasketDTO.PaymentIntentId),
                    o => o.MapFrom(s => s.PaymnetIntentId))
                .ForCtorParam(nameof(BasketDTO.Items),
                    o => o.MapFrom(s => s.Items));
        }
    }
}
