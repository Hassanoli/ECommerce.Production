using AutoMapper;
using E.Commerce.Domain.Contracts;
using E.Commerce.Domain.Entities.BasketModule;
using E.Commerce.Services.Abstraction;
using E.Commerce.Services.Exceptions;
using E.Commerce.Shared.DTOs.BaasketDTOs;
using System.Threading.Tasks;

namespace E.Commerce.Services
{
    public class BasketService : IBasketService
    {
        #region Fields
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _mapper;
        #endregion

        #region Constructor
        public BasketService(IBasketRepository basketRepository, IMapper mapper)
        {
            _basketRepository = basketRepository;
            _mapper = mapper;
        }
        #endregion

        #region CreateOrUpdate Basket
        public async Task<BasketDTO> CreateOrUpdateBasketAsync(BasketDTO basket)
        {
            var customerBasket = _mapper.Map<CustomerBasket>(basket);
            var createdOrUpdatedBasket = await _basketRepository.CreateOrUpdateBasketAsync(customerBasket);
            return _mapper.Map<BasketDTO>(createdOrUpdatedBasket);
        }
        #endregion

        #region Get Basket
        public async Task<BasketDTO> GetBasketAsync(string basketid)
        {
            var basket = await _basketRepository.GetBasketAsync(basketid);
            if (basket == null)
                throw new BasketNotFoundException(basketid);

            return _mapper.Map<BasketDTO>(basket);
        }
        #endregion

        #region Delete Basket
        public Task<bool> DeleteBasketAsync(string id) =>
            _basketRepository.DeleteBasketAsync(id);
        #endregion
    }
}
