using Microsoft.Extensions.Caching.Memory;
using TicketHub.Application.Abstractions;

namespace TicketHub.Infrastructure.Implementations
{
    public class MemoryCacheService : ICacheService
    {
        private readonly IMemoryCache _memoryCache;
        public MemoryCacheService(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken)
        {
            var value = _memoryCache.Get<T>(key);
            return Task.FromResult(value);
        }

        public Task SetAsync<T>(string key, T data, TimeSpan ttl, CancellationToken cancellationToken)
        {
            _memoryCache.Set(key, data, ttl);
            return Task.CompletedTask;
        }

        public Task RemoveAsync(string key, CancellationToken cancellationToken)
        {
            _memoryCache.Remove(key);
            return Task.CompletedTask;
        }
    }
}
