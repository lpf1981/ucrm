using Umbrella.OAuth2.Enums;

namespace Umbrella.OAuth2.Config
{
    /// <summary>
    /// 支付宝服务窗
    /// </summary>
    public class AlipayMPAuthSource : IAuthSource
    {
        public string Authorize()
        {
            return "https://openauth.alipay.com/oauth2/publicAppAuthorize.htm";
        }

        public string AccessToken()
        {
            return "https://openapi.alipay.com/gateway.do";
        }

        public string UserInfo()
        {
            return "https://openapi.alipay.com/gateway.do";
        }

        public string Revoke()
        {
            throw new System.NotImplementedException();
        }

        public string Refresh()
        {
            throw new System.NotImplementedException();
        }

        public string GetName()
        {
            return DefaultAuthSourceTypes.ALIPAY_MP.ToString();
        }
    }
}