namespace Umbrella.Cache
{
    public interface IAbpMultiRedisCache
    {
        Task<T> GetOrAddAsync<T>(string key, Func<Task<T>> factory, TimeSpan? ttl = null, Func<T, IEnumerable<string>>? tagSelector = null);
        Task SetAsync<T>(string key, T value, TimeSpan? ttl = null, IEnumerable<string>? tags = null);
        Task<T?> GetAsync<T>(string key);
        Task RemoveAsync(string key);
        Task RemoveAsync(string[] keys);
        Task RemoveByTagAsync(string tag);
        Task RemoveByTagAsync(string[] tags);
    }

}
