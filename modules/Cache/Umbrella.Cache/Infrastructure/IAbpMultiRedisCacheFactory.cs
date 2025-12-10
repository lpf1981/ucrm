using StackExchange.Redis;

namespace Umbrella.Cache
{
    public interface IAbpMultiRedisCacheFactory
    {
        IAbpMultiRedisCache Create(string module);
    }
}
