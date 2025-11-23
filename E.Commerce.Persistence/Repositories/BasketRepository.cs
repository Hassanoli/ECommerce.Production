using E.Commerce.Domain.Contracts;
using E.Commerce.Domain.Entities.BasketModule;
using StackExchange.Redis;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace E.Commerce.Persistence.Repositories
{
    public class BasketRepository : IBasketRepository
    {
        #region Fields
        private readonly IDatabase _database;
        #endregion

        #region Constructor
        public BasketRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase();
        }
        #endregion

        #region CreateOrUpdate
        public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan timeToLive = default)
        {
            var jsonBasket = JsonSerializer.Serialize(basket);

            var isCreatedOrUpdated = await _database.StringSetAsync(
                basket.Id,
                jsonBasket,
                timeToLive == default ? TimeSpan.FromDays(7) : timeToLive
            );

            if (isCreatedOrUpdated)
            {
                return await GetBasketAsync(basket.Id);
            }

            return null;
        }
        #endregion

        #region Delete
        public async Task<bool> DeleteBasketAsync(string basketId)
            => await _database.KeyDeleteAsync(basketId);
        #endregion

        #region Get
        public async Task<CustomerBasket?> GetBasketAsync(string basketId)
        {
            var basket = await _database.StringGetAsync(basketId);

            if (string.IsNullOrEmpty(basket))
                return null;

            return JsonSerializer.Deserialize<CustomerBasket>(basket!);
        }
        #endregion
    }
}
