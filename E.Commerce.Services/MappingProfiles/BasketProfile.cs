using AutoMapper;
using E.Commerce.Domain.Entities.BasketModule;
using E.Commerce.Shared.DTOs.BaasketDTOs;
using E.Commerce.Shared.DTOs.BasketDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Services.MappingProfiles
{
    public class BasketProfile : Profile
    {
        public BasketProfile()
        {
            CreateMap<BasketDTO , CustomerBasket>().ReverseMap();
            CreateMap<BasketItem , BasketItemDTO>().ReverseMap();

        }
    }
}
