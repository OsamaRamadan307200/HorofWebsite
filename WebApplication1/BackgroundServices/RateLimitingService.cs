using Microsoft.Extensions.Caching.Memory;

namespace WebApplication1.BackgroundServices
{
    public class RateLimitingService
    {
        private readonly IMemoryCache _cache;

        public RateLimitingService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public bool IsRateLimited(string key, int maxRequests = 30, TimeSpan? window = null)
        {
            window ??= TimeSpan.FromMinutes(1);

            var cacheKey = $"rate_limit_{key}";
            var currentCount = _cache.GetOrCreate(cacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = window;
                return 0;
            });

            if (currentCount >= maxRequests)
            {
                return true; // Rate limited
            }

            _cache.Set(cacheKey, currentCount + 1, window.Value);
            return false; // Not rate limited
        }
    }
}
