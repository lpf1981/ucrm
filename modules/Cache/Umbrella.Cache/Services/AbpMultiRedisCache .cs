using Microsoft.Extensions.Caching.Distributed;
using Umbrella.Cache.Infrastructure;
using Volo.Abp.Caching;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Cache
{
    public class AbpMultiRedisCache : IAbpMultiRedisCache
    {
        private readonly IDistributedCache _cache;
        private readonly IDistributedCacheSerializer _serializer;
        private readonly ICurrentTenant _currentTenant;
        private readonly ICacheTagManager _tagManager;

        public AbpMultiRedisCache(
                    IDistributedCache cache,
                    IDistributedCacheSerializer serializer,
                    ICurrentTenant currentTenant,
                    ICacheTagManager tagManager)
        {
            _cache = cache;
            _serializer = serializer;
            _currentTenant = currentTenant;
            _tagManager = tagManager;
        }

        private string GetTenantScopedKey(string key)
        {
            var tenantId = _currentTenant.Id?.ToString() ?? "host";
            return $"TenantId:{tenantId}:{key}";
        }

        public async Task<T> GetOrAddAsync<T>(string key, Func<Task<T>> factory, TimeSpan? ttl = null, Func<T, IEnumerable<string>>? tagSelector = null)
        {
            var scopedKey = GetTenantScopedKey(key);

            var bytes = await _cache.GetAsync(scopedKey);
            var cacheType = _cache.GetType().Name;
            if (bytes != null)
            {
                return _serializer.Deserialize<T>(bytes);
            }

            var data = await factory();
            // 空值不写入缓存，也不触发 tagSelector
            if (data == null)
            {
                return default!;
            }
            var serialized = _serializer.Serialize(data);

            await _cache.SetAsync(scopedKey, serialized, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = ttl ?? TimeSpan.FromMinutes(30)
            });

            if (tagSelector != null)
            {
                var tags = tagSelector(data);
                foreach (var tag in tags)
                {
                    await _tagManager.RegisterAsync(tag, scopedKey);
                }
            }

            return data;
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            var scopedKey = GetTenantScopedKey(key);
            var bytes = await _cache.GetAsync(scopedKey);
            return bytes != null ? _serializer.Deserialize<T>(bytes) : default;
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? ttl = null, IEnumerable<string>? tags = null)
        {
            var scopedKey = GetTenantScopedKey(key);
            var serialized = _serializer.Serialize(value);

            await _cache.SetAsync(scopedKey, serialized, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = ttl ?? TimeSpan.FromMinutes(30)
            });

            if (tags != null)
            {
                foreach (var tag in tags)
                {
                    await _tagManager.RegisterAsync(tag, scopedKey);
                }
            }
        }

        public async Task RemoveAsync(string key)
        {
            var scopedKey = GetTenantScopedKey(key);
            await _cache.RemoveAsync(scopedKey);
        }

        public async Task RemoveAsync(string[] keys)
        {
            foreach (var key in keys)
            {
                var scopedKey = GetTenantScopedKey(key);
                await _cache.RemoveAsync(scopedKey);
            }
        }
        public async Task RemoveByTagAsync(string tag)
        {
            await _tagManager.RemoveByTagAsync(tag);
        }
        public async Task RemoveByTagAsync(string[] tags)
        {
            await _tagManager.RemoveManyByTagsAsync(tags);
        }
    }

}
