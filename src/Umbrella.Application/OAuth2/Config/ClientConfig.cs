namespace Umbrella.OAuth2.Config
{
    /// <summary>
    /// CollectiveOAuth配置类
    /// </summary>
    public class ClientConfig
    {
        /// <summary>
        /// 客户端id：对应各平台的appKey
        /// </summary>
        public string ClientId { get; set; }

        /// <summary>
        /// 客户端Secret：对应各平台的appSecret
        /// </summary>
        public string ClientSecret { get; set; }

        /// <summary>
        /// 登录成功后的回调地址
        /// </summary>
        public string RedirectUri { get; set; }

        /// <summary>
        /// 支付宝公钥：当选择支付宝登录时，该值可用
        /// 对应“RSA2(SHA256)密钥”中的“支付宝公钥”
        /// </summary>
        public string AlipayPublicKey { get; set; }

        /// <summary>
        /// 是否需要申请unionid，目前只针对qq登录
        /// 注：qq授权登录时，获取unionid需要单独发送邮件申请权限。如果个人开发者账号中申请了该权限，可以将该值置为true，在获取openId时就会同步获取unionId
        /// </summary>
        public string UnionId { get; set; }

        /// <summary>
        /// Stack Overflow Key
        /// </summary>
        public string StackOverflowKey { get; set; }

        /// <summary>
        /// 企业微信，授权方的网页应用ID
        /// </summary>
        public string AgentId { get; set; }

        /// <summary>
        /// 企业微信，授权方的网页应用ID
        /// </summary>
        public string Scope { get; set; }
    }
}