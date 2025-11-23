using AutoMapper;
using E.Commerce.Domain.Contracts;
using E.Commerce.Domain.Entities.BasketModule;
using E.Commerce.Services.Abstraction;
using E.Commerce.Shared.DTOs.BaasketDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Services
{
    public class BasketService : IBasketService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _mapper;

        public BasketService(IBasketRepository basketRepository, IMapper mapper)
        {
            _basketRepository = basketRepository;
            _mapper = mapper;
        }
        public async Task<BasketDTO> CreateOrUpdateBasketAsync(BasketDTO basket)
        {
           var CustomerBasket = _mapper.Map<CustomerBasket>(basket);
            var CreatedOrUpdatedBasket = await _basketRepository.CreateOrUpdateBasketAsync(CustomerBasket);
            return _mapper.Map<BasketDTO>(CreatedOrUpdatedBasket);

        }

        public Task<bool> DeleteBasketAsync(string id) => _basketRepository.DeleteBasketAsync(id);


        public async Task<BasketDTO> GetBasketAsync(string id)
        {
           var Basket  = await _basketRepository.GetBasketAsync(id);
              return _mapper.Map<BasketDTO>(Basket);
        }
    }
}
