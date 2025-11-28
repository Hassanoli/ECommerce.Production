using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Domain.Contracts
{
    public interface ICahceRepository
    {
        Task<string?> GetAsync(string CacheKey);

        Task SetAsync(string CacheKey, string CacheValue, TimeSpan TimeToLive);
    }
}
