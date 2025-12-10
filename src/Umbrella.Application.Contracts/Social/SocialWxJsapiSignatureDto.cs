using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Umbrella.Social
{
    /// <summary>
    /// RPC 服务 - 微信公众号 JSAPI 签名 Response DTO
    /// </summary>
    public class SocialWxJsapiSignatureDto
    {
        /// <summary>
        /// 微信公众号的 appId
        /// </summary>
        [JsonPropertyName("appId")]
        public string AppId { get; set; } = string.Empty;

        /// <summary>
        /// 匿名串
        /// </summary>
        [JsonPropertyName("nonceStr")]
        public string NonceStr { get; set; } = string.Empty;

        /// <summary>
        /// 时间戳
        /// </summary>
        [JsonPropertyName("timestamp")]
        public long Timestamp { get; set; }

        /// <summary>
        /// URL
        /// </summary>
        [JsonPropertyName("url")]
        public string Url { get; set; } = string.Empty;

        /// <summary>
        /// 签名
        /// </summary>
        [JsonPropertyName("signature")]
        public string Signature { get; set; } = string.Empty;
    }
}
