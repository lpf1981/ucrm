using Umbrella.OAuth2.Enums;

namespace Umbrella.OAuth2.Config
{
    /// <summary>
    /// Gitlab
    /// </summary>
    public class GitlabAuthSource : IAuthSource
    {
        public string Authorize()
        {
            return "https://gitlab.com/oauth/authorize";
        }

        public string AccessToken()
        {
            return "https://gitlab.com/oauth/token";
        }

        public string UserInfo()
        {
            return "https://gitlab.com/api/v4/user";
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
            return DefaultAuthSourceTypes.GITLAB.ToString();
        }
    }
}