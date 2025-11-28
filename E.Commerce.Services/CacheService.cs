using E.Commerce.Domain.Contracts;
using E.Commerce.Services.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E.Commerce.Services
{
    public class CacheService : ICacheService
    {
        private readonly ICahceRepository _cahceRepository;

        public CacheService(ICahceRepository cahceRepository)
        {
            _cahceRepository = cahceRepository;
        }
        public async Task<string?> GetAsync(string CacheKey)
        {
           return await _cahceRepository.GetAsync(CacheKey);

        }

        public async Task SetAsync(string CacheKey, object CacheValue, TimeSpan TimeToLive)
        {
            var Value = JsonSerializer.Serialize(CacheValue, new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
          await _cahceRepository.SetAsync(CacheKey, Value, TimeToLive);
        }
    }
}
