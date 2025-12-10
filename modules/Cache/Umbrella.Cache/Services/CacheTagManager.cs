using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;
using Umbrella.Cache.Infrastructure;
using Volo.Abp.Caching;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Cache.Services
{
    public class CacheTagManager : ICacheTagManager
    {
        private readonly IDistributedCache _cache;
        private readonly IDistributedCacheSerializer _serializer;
        private readonly ICurrentTenant _currentTenant;
        private readonly IConnectionMultiplexer _multiRedis;

        public CacheTagManager(
            IDistributedCache cache,
            IDistributedCacheSerializer serializer,
            ICurrentTenant currentTenant,
            IConnectionMultiplexer multiRedis)
        {
            _cache = cache;
            _serializer = serializer;
            _currentTenant = currentTenant;
            _multiRedis = multiRedis;
        }

        private string GetTagKey(string tagId)
        {
            var tenantId = _currentTenant.Id?.ToString() ?? "host";
            return $"TenantId:{tenantId}:Tag:{tagId}";
        }

        public async Task RegisterAsync(string tagId, string key)
        {
            var tagKey = GetTagKey(tagId);
            var data = await _cache.GetAsync(tagKey);
            var keyList = data != null
                ? _serializer.Deserialize<List<string>>(data)
                : new List<string>();

            if (!keyList.Contains(key))
            {
                keyList.Add(key);
                var serialized = _serializer.Serialize(keyList);
                await _cache.SetAsync(tagKey, serialized, new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = null
                });
            }
        }

        /// <summary>
        /// 批量将 key 绑定到多个 tag 下（调用 RegisterAsync 多次）
        /// </summary>
        public async Task RegisterAsync(string key, string[] tags)
        {
            if (tags == null || tags.Length == 0)
                return;

            foreach (var tag in tags.Distinct())
            {
                if (!string.IsNullOrWhiteSpace(tag))
                {
                    await RegisterAsync(tag, key);
                }
            }
        }

        public async Task<List<string>> GetKeysByTagAsync(string tagId)
        {
            var tagKey = GetTagKey(tagId);
            var data = await _cache.GetAsync(tagKey);
            return data != null ? _serializer.Deserialize<List<string>>(data) : new List<string>();
        }

        public async Task RemoveByTagAsync(string tagId)
        {
            var tagKey = GetTagKey(tagId);
            var data = await _cache.GetAsync(tagKey);
            if (data == null) return;

            var keys = _serializer.Deserialize<List<string>>(data);
            foreach (var key in keys)
            {
                await _cache.RemoveAsync(key);
            }

            //await _cache.RemoveAsync(tagKey);
        }

        private const string BatchDeleteScript = @"
        for i, key in ipairs(KEYS) do
              redis.call('del', key)
        end
        return 1";

        /// <summary>
        /// 按多个标签删除所有缓存项
        /// </summary>
        public async Task RemoveManyByTagsAsync(params string[] tags)
        {
            if (tags == null || tags.Length == 0)
                return;

            var redisDb = _multiRedis.GetDatabase();

            var keyArray = tags.Select(k => (RedisKey)k).ToArray();

            await redisDb.ScriptEvaluateAsync(
                BatchDeleteScript,
                keyArray
            );
        }
    }
}
