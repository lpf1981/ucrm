using Umbrella.OAuth2.Enums;

namespace Umbrella.OAuth2.Config
{
    /// <summary>
    /// Google(谷歌)
    /// </summary>
    public class GoogleAuthSource : IAuthSource
    {
        public string Authorize()
        {
            return "https://accounts.google.com/o/oauth2/v2/auth";
        }

        public string AccessToken()
        {
            return "https://www.googleapis.com/oauth2/v4/token";
        }

        public string UserInfo()
        {
            return "https://www.googleapis.com/oauth2/v3/userinfo";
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
            return DefaultAuthSourceTypes.GOOGLE.ToString();
        }
    }
}