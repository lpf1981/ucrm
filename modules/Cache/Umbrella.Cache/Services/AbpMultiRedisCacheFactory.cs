using Umbrella.Cache.Infrastructure;
using Umbrella.Cache.Services;
using Volo.Abp.Caching;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Cache
{
    public class AbpMultiRedisCacheFactory : IAbpMultiRedisCacheFactory
    {
        private readonly IRedisCacheFactory _redisFactory;
        private readonly IDistributedCacheSerializer _serializer;
        private readonly ICurrentTenant _currentTenant;

        public AbpMultiRedisCacheFactory(
            IRedisCacheFactory redisFactory,
            IDistributedCacheSerializer serializer,
            ICurrentTenant currentTenant)
        {
            _redisFactory = redisFactory;
            _serializer = serializer;
            _currentTenant = currentTenant;
        }

        public IAbpMultiRedisCache Create(string module)
        {
            var cache = _redisFactory.Create(module.ToLower());
            var connection = _redisFactory.CreateConnection(module.ToLower());
            var _tagManager = new CacheTagManager(cache, _serializer, _currentTenant, connection);
            return new AbpMultiRedisCache(cache, _serializer, _currentTenant, _tagManager);
        }
    }
}
