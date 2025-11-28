using E.Commerce.Domain.Contracts;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Persistence.Repositories
{
    public class CahceRepository : ICahceRepository

    {
        private readonly IDatabase _database;
        public CahceRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase();
        }
        public  async Task<string?> GetAsync(string CacheKey)
        {
            var CacheValue =  await _database.StringGetAsync(CacheKey);
            return CacheValue.IsNullOrEmpty ? null : CacheValue.ToString();
        }

        public async Task SetAsync(string CacheKey, string CacheValue, TimeSpan TimeToLive)
        {
           await _database.StringSetAsync(CacheKey, CacheValue, TimeToLive);
        }
    }
}
