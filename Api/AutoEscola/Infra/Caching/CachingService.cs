
using Microsoft.Extensions.Caching.Distributed;
using System.Data;

namespace AutoEscola.Infra.Caching
{
    public class CachingService : ICachingService
    {
        private readonly IDistributedCache _cache;
        private readonly DistributedCacheEntryOptions _options;
        public CachingService(IDistributedCache cache)
        {
            _cache = cache;
            _options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1),
                SlidingExpiration = TimeSpan.FromMinutes(30)
            };
        }
        public async Task<string> GetAsync(string key)
        {
            return await _cache.GetStringAsync(key);
        }

        public async Task RemoveAsync(string key)
        {
            await _cache.RemoveAsync(key);
        }

        public async Task SetAsync(string key, string value, TimeSpan? absoluteExpiration = null, TimeSpan? slidingExpiration = null)
        {
            DistributedCacheEntryOptions cacheOptions = this.SetCacheOptions(absoluteExpiration, slidingExpiration);

            await _cache.SetStringAsync(key, value, cacheOptions);

        }

        public async Task UpdateAsync(string key, string value, TimeSpan? absoluteExpiration = null, TimeSpan? slidingExpiration = null)
        {
            var recoveredCache = await _cache.GetStringAsync(key);

            if (recoveredCache == null)
            {
                throw new Exception("valor não encontrado em cache");
            }

            await this.RemoveAsync(key);
            await this.SetAsync(key, value, absoluteExpiration, slidingExpiration);
        }

        private DistributedCacheEntryOptions SetCacheOptions(TimeSpan? absoluteExpiration, TimeSpan? slidingExpiration)
        {
            var options = new DistributedCacheEntryOptions();

            if (absoluteExpiration.HasValue)
            {
                options.AbsoluteExpirationRelativeToNow = absoluteExpiration;
            } else {
                options.AbsoluteExpirationRelativeToNow = _options.AbsoluteExpirationRelativeToNow;
            }

            if (slidingExpiration.HasValue)
            {
                options.SlidingExpiration = slidingExpiration;
            } else {
                options.SlidingExpiration = _options.SlidingExpiration;
            }

            return options;
        }
    }
}
