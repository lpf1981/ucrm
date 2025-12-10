using Umbrella.OAuth2.Enums;

namespace Umbrella.OAuth2.Config
{
    /// <summary>
    /// 腾讯QQ
    /// </summary>
    public class QQAuthSource : IAuthSource
    {
        public string Authorize()
        {
            return "https://graph.qq.com/oauth2.0/authorize";
        }

        public string AccessToken()
        {
            return "https://graph.qq.com/oauth2.0/token";
        }

        public string UserInfo()
        {
            return "https://graph.qq.com/user/get_user_info";
        }

        public string Revoke()
        {
            throw new System.NotImplementedException();
        }

        public string Refresh()
        {
            return "https://graph.qq.com/oauth2.0/token";
        }

        public string GetName()
        {
            return DefaultAuthSourceTypes.QQ.ToString();
        }
    }
}