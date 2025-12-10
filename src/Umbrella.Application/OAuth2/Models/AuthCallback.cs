namespace Umbrella.OAuth2.Models
{
    public class AuthCallback
    {
        /// <summary>
        /// 访问AuthorizeUrl后回调时带的参数code
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 访问AuthorizeUrl后回调时带的参数auth_code，该参数目前只使用于支付宝登录
        /// </summary>
        public string Auth_code { get; set; }

        /// <summary>
        /// 访问AuthorizeUrl后回调时带的参数state，用于和请求AuthorizeUrl前的state比较，防止CSRF攻击
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// 华为授权登录接受code的参数名
        /// </summary>
        public string Authorization_code { get; set; }

        /// <summary>
        /// Twitter回调后返回的oauth_token
        /// </summary>
        public string OauthToken { get; set; }

        /// <summary>
        /// Twitter回调后返回的oauth_verifier
        /// </summary>
        public string OauthVerifier { get; set; }
    }
}