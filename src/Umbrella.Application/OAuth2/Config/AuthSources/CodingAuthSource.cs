using Umbrella.OAuth2.Enums;

namespace Umbrella.OAuth2.Config
{
    /// <summary>
    /// Coding扣钉
    /// </summary>
    public class CodingAuthSource : IAuthSource
    {
        public string Authorize()
        {
            return "https://coding.net/oauth_authorize.html";
        }

        public string AccessToken()
        {
            return "https://coding.net/api/oauth/access_token";
        }

        public string UserInfo()
        {
            return "https://coding.net/api/account/current_user";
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
            return DefaultAuthSourceTypes.CODING.ToString();
        }
    }
}