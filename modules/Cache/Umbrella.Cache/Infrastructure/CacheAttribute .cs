namespace Umbrella.Cache
{
    [AttributeUsage(AttributeTargets.Method, Inherited = true)]
    public class CachePutAttribute : Attribute
    {
        public string KeyTemplate { get; }
        public string Module { get; }
        public int CacheKeyParamIndex { get; }
        public int TtlMinutes { get; }
        public Type? KeyGeneratorType { get; }

        public CachePutAttribute(
            string keyTemplate,
            string module,
            int cacheKeyParamIndex = 0,
            Type? keyGeneratorType = null)
        {
            KeyTemplate = keyTemplate;
            Module = module.ToLower();
            CacheKeyParamIndex = cacheKeyParamIndex;
            TtlMinutes = Random.Shared.Next(30, 180);
            KeyGeneratorType = keyGeneratorType;
        }
    }

    [AttributeUsage(AttributeTargets.Method, Inherited = true)]
    public class CacheEvictAttribute : Attribute
    {
        public string KeyTemplate { get; }
        public string Module { get; }
        public int CacheKeyParamIndex { get; }

        public CacheEvictAttribute(string keyTemplate, string module, int cacheKeyParamIndex = 0)
        {
            KeyTemplate = keyTemplate;
            Module = module.ToLower();
            CacheKeyParamIndex = cacheKeyParamIndex;
        }
    }

}
