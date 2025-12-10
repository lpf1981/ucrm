using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace Umbrella.Tools
{
    public class HttpUtils
    {
        private static readonly HttpClient httpClient = new HttpClient();

        #region Methods

        #region 检测网页地址

        /// <summary>
        /// 检测网页地址
        /// </summary>
        /// <param name="url">URL地址</param>
        /// <param name="key">key值</param>
        /// <param name="value">值</param>
        /// <returns></returns>
        public static string ReplaceUrlQuery(string url, string key, string value)
        {
            var uriBuilder = new UriBuilder(url);
            var query = HttpUtility.ParseQueryString(uriBuilder.Query);

            // Remove the existing key
            query.Remove(key);

            // Add the new key-value pair
            query.Add(key, value);

            // Update the URI with the new query string
            uriBuilder.Query = query.ToString();
            return uriBuilder.ToString();
        }
        #endregion

        #region 拼接 URL

        /// <summary>
        /// 拼接 URL
        /// </summary>
        /// <param name="baseUrl">基础 URL</param>
        /// <param name="query">查询参数</param>
        /// <param name="keys">query 的 key，对应的原本的 key 的映射。例如说 query 里有个 key 是 xx，实际它的 key 是 extra_xx，则通过 keys 里添加这个映射</param>
        /// <param name="fragment">URL 的 fragment，即拼接到 # 中</param>
        /// <returns>拼接后的 URL</returns>
        public static string Append(string baseUrl, Dictionary<string, object> query, Dictionary<string, string> keys, bool fragment)
        {
            var uriBuilder = new UriBuilder(baseUrl);
            var uri = uriBuilder.Uri;

            var template = new UriBuilder
            {
                Scheme = uri.Scheme,
                Host = uri.Host,
                Port = uri.Port,
                UserName = uri.UserInfo,
                Path = uri.AbsolutePath
            };

            // Append fragment or query parameters
            if (fragment)
            {
                var values = new StringBuilder();

                // Append existing fragment if present
                if (!string.IsNullOrEmpty(uri.Fragment))
                {
                    values.Append(uri.Fragment.Trim('#'));
                }

                foreach (var key in query.Keys)
                {
                    if (values.Length > 0)
                    {
                        values.Append("&");
                    }

                    var name = keys != null && keys.ContainsKey(key) ? keys[key] : key;
                    values.Append($"{name}{{{key}}}");
                }

                if (values.Length > 0)
                {
                    uriBuilder.Fragment = values.ToString();
                }
                var encoded = template.ToString(); 
                return encoded + template.Fragment;
            }
            else
            {
                var queryParams = new List<string>();
                foreach (var key in query.Keys)
                {
                    var name = keys != null && keys.ContainsKey(key) ? keys[key] : key;
                    queryParams.Add($"{name}={{ {key} }}");
                }

                if (queryParams.Count > 0)
                {
                    var queryString = string.Join("&", queryParams);
                    template.Query = queryString;
                }

                template.Fragment = uri.Fragment; // Retain the existing fragment
                return template.ToString();
            }
        }
        #endregion

        #region
        public static string[] ObtainBasicAuthorization(HttpRequest request)
        {
            string clientId = null;
            string clientSecret = null;

            // 1. Try to get from the Authorization header
            if (request.Headers.TryGetValue("Authorization", out var authorization))
            {
                if (authorization.ToString().StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
                {
                    var encodedCredentials = authorization.ToString().Substring("Basic ".Length).Trim();
                    var decodedCredentials = Encoding.UTF8.GetString(Convert.FromBase64String(encodedCredentials));
                    var credentials = decodedCredentials.Split(':', 2); // Split into two parts

                    if (credentials.Length == 2)
                    {
                        clientId = credentials[0];
                        clientSecret = credentials[1];
                    }
                }
            }

            // 2. If not found in the header, try to get from query parameters
            if (string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(clientSecret))
            {
                clientId = request.Query["client_id"];
                clientSecret = request.Query["client_secret"];
            }

            // 3. If both are not empty, return them
            if (!string.IsNullOrEmpty(clientId) && !string.IsNullOrEmpty(clientSecret))
            {
                return new[] { clientId, clientSecret };
            }

            return null;
        }
        #endregion

        #region HTTP post 请求

        /// <summary>
        /// HTTP post 请求，基于 {@link cn.hutool.http.HttpUtil} 实现
        /// </summary>
        /// <param name="url">URL</param>
        /// <param name="headers">请求头</param>
        /// <param name="requestBody">请求体</param>
        /// <returns>请求结果</returns>
        public static async Task<string> PostAsync(string url, Dictionary<string, string>? headers, string requestBody)
        {
            using (var requestMessage = new HttpRequestMessage(HttpMethod.Post, url))
            {
                // Add headers to the request
                if (headers != null)
                {
                    foreach (var header in headers)
                    {
                        requestMessage.Headers.Add(header.Key, header.Value);
                    }
                }

                // Set the request body
                if (!string.IsNullOrEmpty(requestBody))
                {
                    requestMessage.Content = new StringContent(requestBody, Encoding.UTF8, "application/json");
                }

                // Send the request and get the response
                var response = await httpClient.SendAsync(requestMessage);
                response.EnsureSuccessStatusCode(); // Throws if not a success code.

                return await response.Content.ReadAsStringAsync();
            }
        }
        #endregion

        #region HTTP get 请求

        /// <summary>
        /// HTTP get 请求，基于 {@link cn.hutool.http.HttpUtil} 实现
        /// </summary>
        /// <param name="url">URL</param>
        /// <param name="headers">请求头</param>
        /// <returns>请求结果</returns>
        public static async Task<string> GetAsync(string url, Dictionary<string, string> headers)
        {
            using (var requestMessage = new HttpRequestMessage(HttpMethod.Get, url))
            {
                // Add headers to the request
                if (headers != null)
                {
                    foreach (var header in headers)
                    {
                        requestMessage.Headers.Add(header.Key, header.Value);
                    }
                }

                // Send the request and get the response
                var response = await httpClient.SendAsync(requestMessage);
                response.EnsureSuccessStatusCode(); // Throws if not a success code.

                return await response.Content.ReadAsStringAsync();
            }
        }

        public static string Sha256Hex(string data, string charset = "UTF-8")
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.GetEncoding(charset).GetBytes(data);
                var hash = sha256.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
            }
        }

        public static T FindAll<T>(Regex pattern, string content, int group, T collection) where T : ICollection<string>
        {
            if (pattern != null && content != null)
            {
                if (collection == null)
                {
                    throw new ArgumentNullException(nameof(collection), "Collection must not be null!");
                }

                var matches = pattern.Matches(content);
                foreach (Match match in matches)
                {
                    if (match.Groups.Count > group)
                    {
                        collection.Add(match.Groups[group].Value);
                    }
                }

                return collection;
            }
            return default;
        }

        #endregion

        #endregion

        #region Utility
        private static string Append(string baseUrl, Dictionary<string, object> query, bool fragment)
        {
            return Append(baseUrl, query, null, fragment);
        }
        #endregion
    }

}
