using System.Text;
using System.Text.Json.Serialization;
using System.Text.Json;
using System.Security.Cryptography;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Diagnostics;
using System.Collections;

namespace Umbrella.Cache
{
    public class SafeCacheKeyGenerator
    {
        public static string Generate(object param)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };

            var json = JsonSerializer.Serialize(param, options);
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(json));
            return Convert.ToBase64String(hash).Replace("=", "").Substring(0, 16);
        }

        public static string GenerateKey(object[] methodArguments)
        {
            if (methodArguments == null || methodArguments.Length == 0)
                return "";

            var obj = methodArguments[0]; // 这里默认只序列化第0个参数，按需改
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };
            string json = JsonSerializer.Serialize(obj, options);
            return Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(json)))
                .Replace("=", "")
                .Substring(0, 16);
        }

        //public static string ToSafeCacheKey(object obj)
        //{
        //    var options = new JsonSerializerOptions
        //    {
        //        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        //        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        //    };
        //    string json = JsonSerializer.Serialize(obj, options);
        //    return Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(json)))
        //                  .Replace("=", "").Substring(0, 16); // 截断留前缀
        //}

        //public static string ToSafeCacheKey(object obj)
        //{
        //    if (obj == null) return string.Empty;

        //    // 尝试将对象转换成属性字典
        //    var dict = new Dictionary<string, object>();

        //    var type = obj.GetType();
        //    var props = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
        //    foreach (var prop in props)
        //    {
        //        var name = prop.Name;
        //        var value = prop.GetValue(obj);
        //        dict[name] = value;
        //    }

        //    // 拼接 key:value;key2:value2 格式
        //    var parts = dict
        //        .Where(kv => kv.Value != null)
        //        .Select(kv => $"{kv.Key}:{kv.Value}")
        //        .ToArray();

        //    return string.Join(";", parts);
        //}

        /// <summary>
        /// 新增重载方法，接收多个参数，自动封装为匿名对象
        /// </summary>
        public static string ToSafeCacheKey(params object[] values)
        {
            return ToSafeCacheKeyInternal(GetCallerName(), values);
        }

        private static string GetCallerName()
        {
            var stackTrace = new StackTrace();
            for (int i = 1; i < stackTrace.FrameCount; i++)
            {
                var method = stackTrace.GetFrame(i).GetMethod();
                var declaringType = method.DeclaringType;
                var methodName = method.Name;

                // 排除当前类内部调用
                if (declaringType == typeof(SafeCacheKeyGenerator))
                    continue;

                // 忽略编译器生成的 async 状态机
                if (declaringType?.FullName?.StartsWith("System.Runtime.CompilerServices") == true)
                    continue;

                // 排除编译器生成的 async/iterator 状态机
                if (declaringType?.Name.Contains("<") == true || methodName == "MoveNext")
                    continue;

                // 这里加一个判定：排除 Task/Async Builder
                if (declaringType?.FullName?.Contains("AsyncTaskMethodBuilder") == true)
                    continue;

                // 排除 Task/ThreadPool 等内部方法
                if (declaringType?.Namespace?.StartsWith("System.Threading") == true)
                    continue;

                return $"{declaringType?.FullName}:{methodName}";
            }

            return "UnknownCaller";
        }


        private static string ToSafeCacheKeyInternal(string caller, object[] values)
        {
            var transformed = new List<string>();

            // 先加 caller
            if (!string.IsNullOrEmpty(caller))
                transformed.Add(caller);

            foreach (var v in values)
            {
                transformed.Add(SerializeValue(v));
            }

            var wrapped = new { values = transformed };
            var json = JsonSerializer.Serialize(wrapped);
            return json;
        }

        private static string SerializeValue(object v)
        {
            if (v == null) return "null";

            // Lambda 表达式保留原样
            if (v is LambdaExpression lambda) return lambda.ToString();

            var t = v.GetType();

            // 简单类型直接 ToString
            if (IsSimpleType(t))
            {
                if (v is Guid g) return g.ToString("D"); // 格式化 GUID
                return v.ToString();
            }

            // 如果是 IEnumerable（但不是 string），展开
            if (v is IEnumerable enumerable && !(v is string))
            {
                var items = new List<string>();
                foreach (var item in enumerable)
                {
                    items.Add(SerializeValue(item)); // 递归处理每个元素
                }
                return $"[{string.Join(",", items)}]";
            }

            // 复杂对象序列化 JSON
            return JsonSerializer.Serialize(v);
        }

        private static bool IsSimpleType(Type type)
        {
            var t = Nullable.GetUnderlyingType(type) ?? type;
            return t.IsPrimitive || t.IsEnum || t == typeof(string) || t == typeof(decimal)
                || t == typeof(DateTime) || t == typeof(Guid) || t == typeof(DateTimeOffset);
        }

        public static string ToSafeCacheKey(object obj)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };
            string json = JsonSerializer.Serialize(obj, options);
            return json;
            //var key = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(json)))
            //              .Replace("=", ""); 

            //return key.Length > 128 ? key.Substring(0, 128) : key;// 截断留前缀
        }
    }
}
