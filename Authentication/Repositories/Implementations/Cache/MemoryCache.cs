using Authentication.Repositories.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace Authentication.Repositories.Implementations.Cache
{
    public class MemoryCache : ICache
    {
        private readonly IMemoryCache _memoryCache;

        public MemoryCache(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
            => _memoryCache.Get<T?>(key);

        public async Task SetAsync<T>(string key, T value, TimeSpan expiration, CancellationToken cancellationToken = default)
        {
            _memoryCache.Set(key, value, new MemoryCacheEntryOptions()
            {
                AbsoluteExpirationRelativeToNow = expiration
            });
        }

        public async Task RemoveAsync(string key, CancellationToken cancellationToken)
        {
            _memoryCache.Remove(key);
        }
    }
}
