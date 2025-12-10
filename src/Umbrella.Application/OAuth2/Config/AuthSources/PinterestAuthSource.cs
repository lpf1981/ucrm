using Umbrella.OAuth2.Enums;

namespace Umbrella.OAuth2.Config
{
    /// <summary>
    /// Pinterest
    /// </summary>
    public class PinterestAuthSource : IAuthSource
    {
        public string Authorize()
        {
            return "https://api.pinterest.com/oauth";
        }

        public string AccessToken()
        {
            return "https://api.pinterest.com/v1/oauth/token";
        }

        public string UserInfo()
        {
            return "https://api.pinterest.com/v1/me";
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
            return DefaultAuthSourceTypes.PINTEREST.ToString();
        }
    }
}