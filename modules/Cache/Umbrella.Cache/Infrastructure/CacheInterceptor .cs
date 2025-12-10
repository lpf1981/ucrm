using System.Reflection;
using Volo.Abp.DynamicProxy;

namespace Umbrella.Cache
{
    public class CacheInterceptor : AbpInterceptor
    {
        private readonly IAbpMultiRedisCacheFactory _cacheFactory;

        public CacheInterceptor(IAbpMultiRedisCacheFactory cacheFactory)
        {
            _cacheFactory = cacheFactory;
        }

        public override async Task InterceptAsync(IAbpMethodInvocation invocation)
        {
            var method = invocation.Method;
            // 先读 EvictAttr（前置或后置都可以，根据需求）
            var evictAttr = method.GetCustomAttribute<CacheEvictAttribute>(true);

            // 再读 PutAttr
            var putAttr = method.GetCustomAttribute<CachePutAttribute>(true);

            // 如果有 Evict，先执行方法，再清除缓存
            // 如果只有 Put，就执行完再缓存
            // 如果二者都有，同样都是在 Proceed 后处理
            // 先执行方法本体
            await invocation.ProceedAsync();

            // 取到方法返回值（支持 Task 和 Task<T>）
            object? returnValue = null;
            var returnType = invocation.Method.ReturnType;
            if (returnType == typeof(Task))
            {
                // 无返回值 Task
            }
            else if (returnType.IsGenericType && returnType.GetGenericTypeDefinition() == typeof(Task<>))
            {
                // Task<T>
                // 等待任务完成
                var task = (Task)invocation.ReturnValue!;
                await task;
                // 通过反射取 Result
                returnValue = invocation.ReturnValue!
                    .GetType()
                    .GetProperty("Result")!
                    .GetValue(invocation.ReturnValue);
            }
            else
            {
                // 同步方法（一般不用 ABP 拦截同步）
                returnValue = invocation.ReturnValue;
            }

            // ------ CacheEvict ------
            if (evictAttr != null)
            {
                // 根据 paramIndex 和 KeyTemplate 构造具体 Key
                var param = invocation.Arguments[evictAttr.CacheKeyParamIndex];
                var keyPart = param?.ToString() ?? "";
                var key = string.Format(evictAttr.KeyTemplate, keyPart);
                var cache = _cacheFactory.Create(evictAttr.Module);
                await cache.RemoveAsync(key);
            }

            // ------ CachePut ------
            if (putAttr != null && returnValue != null)
            {
                // 构造 key
                var paramForKey = invocation.Arguments[putAttr.CacheKeyParamIndex];
                string keyPart;
                if (putAttr.KeyGeneratorType != null)
                {
                    keyPart = SafeCacheKeyGenerator.Generate(paramForKey!);
                }
                else keyPart = paramForKey?.ToString() ?? "";

                var key = string.Format(putAttr.KeyTemplate, keyPart);
                var cache = _cacheFactory.Create(putAttr.Module);
                var ttl = TimeSpan.FromMinutes(putAttr.TtlMinutes);

                // 把真正的对象 result 存进去
                await cache.SetAsync(key, returnValue, ttl);
            }
        }
    }
}
