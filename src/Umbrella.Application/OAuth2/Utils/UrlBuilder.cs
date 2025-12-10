using System;
using System.Collections.Generic;

namespace Umbrella.OAuth2.Utils
{
    public class UrlBuilder
    {
        private  Dictionary<string, object> paramDic = new Dictionary<string, object>();
        private string baseUrl;

        private UrlBuilder()
        {

        }

        /// <summary>
        /// 基础路径
        /// </summary>
        /// <param name="baseUrl">UrlBuilder</param>
        /// <returns></returns>
        public static UrlBuilder FromBaseUrl(string baseUrl)
        {
            UrlBuilder builder = new UrlBuilder();
            builder.baseUrl = baseUrl;
            return builder;
        }

        /// <summary>
        /// 添加参数
        /// </summary>
        /// <param name="key">参数名称</param>
        /// <param name="value">参数值</param>
        /// <returns>UrlBuilder</returns>
        public UrlBuilder QueryParam(string key, object value)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                throw new Exception("参数名不能为空");
            }

            string valueAsString = (value != null ? Convert.ToString(value) : null);
            this.paramDic.Add(key, valueAsString);
            return this;
        }

        /// <summary>
        /// 构造url
        /// </summary>
        /// <returns></returns>
        public string Build()
        {
            return this.Build(false);
        }

        /// <summary>
        /// 构造url
        /// </summary>
        /// <param name="encode">转码</param>
        /// <returns></returns>
        public string Build(bool encode)
        {
            if (this.paramDic.Count == 0 || this.paramDic == null)
            {
                return this.baseUrl;
            }
            string baseUrl = this.AppendIfNotContain(this.baseUrl, "?", "&");
            string paramString = GlobalAuthUtil.ParseMapToString(this.paramDic);
            return baseUrl + paramString;
        }

        /// <summary>
        /// 如果给定字符串{@code str}中不包含{@code appendStr}，则在{@code str}后追加{@code appendStr}；
        /// 如果已包含{@code appendStr}，则在{@code str}后追加{@code otherwise}
        /// </summary>
        /// <param name="str">给定的字符串</param>
        /// <param name="appendStr">需要追加的内容</param>
        /// <param name="otherwise">当{@code appendStr}不满足时追加到{@code str}后的内容</param>
        /// <returns>追加后的字符串</returns>
        public string AppendIfNotContain(string str, string appendStr, string otherwise)
        {
            if (string.IsNullOrWhiteSpace(str) || string.IsNullOrWhiteSpace(appendStr))
            {
                return str;
            }
            if (str.Contains(appendStr))
            {
                return str + otherwise;
            }
            return str + appendStr;
        }
    }
}