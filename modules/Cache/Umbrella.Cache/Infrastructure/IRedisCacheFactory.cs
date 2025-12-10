using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;

namespace Umbrella.Cache
{
    public interface IRedisCacheFactory
    {
        IDistributedCache Create(string name);

        IConnectionMultiplexer CreateConnection(string name);
    }

}
