using Umbrella.OAuth2.Enums;

namespace Umbrella.OAuth2.Config
{
    /// <summary>
    /// Linkin领英
    /// </summary>
    public class LinkedInAuthSource : IAuthSource
    {
        public string Authorize()
        {
            return "https://www.linkedin.com/oauth/v2/authorization";
        }

        public string AccessToken()
        {
            return "https://www.linkedin.com/oauth/v2/AccessToken";
        }

        public string UserInfo()
        {
            return "https://api.linkedin.com/v2/me";
        }

        public string Revoke()
        {
            throw new System.NotImplementedException();
        }

        public string Refresh()
        {
            return "https://www.linkedin.com/oauth/v2/AccessToken";
        }

        public string GetName()
        {
            return DefaultAuthSourceTypes.LINKEDIN.ToString();
        }
    }
}