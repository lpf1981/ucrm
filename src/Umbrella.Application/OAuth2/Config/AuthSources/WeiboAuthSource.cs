using Umbrella.OAuth2.Enums;

namespace Umbrella.OAuth2.Config
{
    /// <summary>
    /// 微博
    /// </summary>
    public class WeiboAuthSource : IAuthSource
    {
        public string Authorize()
        {
            return "https://api.weibo.com/oauth2/authorize";
        }

        public string AccessToken()
        {
            return "https://api.weibo.com/oauth2/access_token";
        }

        public string UserInfo()
        {
            return "https://api.weibo.com/2/users/show.json";
        }

        public string Revoke()
        {
            return "https://api.weibo.com/oauth2/revokeoauth2";
        }

        public string Refresh()
        {
            throw new System.NotImplementedException();
        }

        public string GetName()
        {
            return DefaultAuthSourceTypes.WEIBO.ToString();
        }
    }
}