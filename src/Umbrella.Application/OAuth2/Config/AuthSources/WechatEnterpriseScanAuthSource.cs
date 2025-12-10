using Umbrella.OAuth2.Enums;

namespace Umbrella.OAuth2.Config
{
    /// <summary>
    /// 企业微信扫码
    /// </summary>
    public class WechatEnterpriseScanAuthSource : IAuthSource
    {

        public string AccessToken()
        {
            return "https://qyapi.weixin.qq.com/cgi-bin/gettoken";
        }

        public string Authorize()
        {
            return "https://open.work.weixin.qq.com/wwopen/sso/qrConnect";
        }

        public string GetName()
        {
            return DefaultAuthSourceTypes.WECHAT_ENTERPRISE_SCAN.ToString();
        }

        public string Refresh()
        {
            throw new System.NotImplementedException();
        }

        public string Revoke()
        {
            throw new System.NotImplementedException();
        }

        public string UserInfo()
        {
            return "https://qyapi.weixin.qq.com/cgi-bin/user/getuserinfo";
        }
    }
}