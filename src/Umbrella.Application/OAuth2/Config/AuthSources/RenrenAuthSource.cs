using Umbrella.OAuth2.Enums;

namespace Umbrella.OAuth2.Config
{
    /// <summary>
    /// 人人网
    /// </summary>
    public class RenrenAuthSource : IAuthSource
    {
        public string Authorize()
        {
            return "https://graph.renren.com/oauth/authorize";
        }

        public string AccessToken()
        {
            return "https://graph.renren.com/oauth/token";
        }

        public string UserInfo()
        {
            return "https://api.renren.com/v2/user/get";
        }

        public string Revoke()
        {
            throw new System.NotImplementedException();
        }

        public string Refresh()
        {
            return "https://graph.renren.com/oauth/token";
        }

        public string GetName()
        {
            return DefaultAuthSourceTypes.RENREN.ToString();
        }
    }
}