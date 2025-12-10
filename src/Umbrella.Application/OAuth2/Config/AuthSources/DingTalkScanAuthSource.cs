using Umbrella.OAuth2.Enums;
using Umbrella.Enums;
namespace Umbrella.OAuth2.Config
{
    /// <summary>
    /// 钉钉扫码
    /// </summary>
    public class DingTalkScanAuthSource : IAuthSource
    {
        public string Authorize()
        {
            return "https://oapi.dingtalk.com/connect/qrconnect";
        }

        public string AccessToken()
        {
            throw new System.NotImplementedException(AuthResponseStatus.UNSUPPORTED.GetDesc());
        }

        public string UserInfo()
        {
            return "https://oapi.dingtalk.com/sns/getuserinfo_bycode"; ;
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
            return DefaultAuthSourceTypes.DINGTALK_SCAN.ToString();
        }
    }
}