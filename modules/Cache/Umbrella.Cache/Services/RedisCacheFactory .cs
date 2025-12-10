using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using System.Collections.Concurrent;

namespace Umbrella.Cache
{
    public class RedisCacheFactory : IRedisCacheFactory
    {
        private readonly IOptionsMonitor<RedisCacheOptions> _options;

        private readonly ConcurrentDictionary<string, IConnectionMultiplexer> _connections
        = new ConcurrentDictionary<string, IConnectionMultiplexer>();

        public RedisCacheFactory(IOptionsMonitor<RedisCacheOptions> options)
        {
            _options = options;
        }

        public IDistributedCache Create(string name)
        {
            var opts = _options.Get(name);
            return new RedisCache(Options.Create(opts));
        }


        /// <summary>
        /// 新增：创建 IConnectionMultiplexer（并缓存，不重复创建）
        /// </summary>
        public IConnectionMultiplexer CreateConnection(string name)
        {
            return _connections.GetOrAdd(name, key =>
            {
                var opts = _options.Get(key);

                if (string.IsNullOrWhiteSpace(opts.Configuration))
                    throw new Exception($"Redis configuration for '{key}' is missing.");

                return ConnectionMultiplexer.Connect(opts.Configuration);
            });
        }
    }

}
