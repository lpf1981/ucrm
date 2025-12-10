using System;
using System.Collections.Generic;
using Umbrella.OAuth2.Cache;
using Umbrella.OAuth2.Config;
using Umbrella.OAuth2.Enums;
using Umbrella.OAuth2.Models;
using Umbrella.OAuth2.Utils;

namespace Umbrella.OAuth2.Request
{
    public class GitlabAuthRequest : DefaultAuthRequest
    {
        public GitlabAuthRequest(ClientConfig config) : base(config, new GitlabAuthSource())
        {
        }

        public GitlabAuthRequest(ClientConfig config, IAuthStateCache authStateCache)
            : base(config, new GitlabAuthSource(), authStateCache)
        {
        }

        protected override AuthToken GetAccessToken(AuthCallback authCallback)
        {
            var response = DoPostAuthorizationCode(authCallback.Code);
            var AccessTokenObject = response.ParseObject();

            this.CheckResponse(AccessTokenObject);

            var authToken = new AuthToken();
            authToken.AccessToken = AccessTokenObject.GetString("access_token");
            authToken.refreshToken = AccessTokenObject.GetString("refresh_token");
            authToken.idToken = AccessTokenObject.GetString("id_token");
            authToken.tokenType = AccessTokenObject.GetString("token_type");
            authToken.scope = AccessTokenObject.GetString("scope");
            authToken.code = authCallback.Code;

            return authToken;
        }


        protected override AuthUser GetUserInfo(AuthToken authToken)
        {
            var response = DoGetUserInfo(authToken);
            var userObj = response.ParseObject();

            this.CheckResponse(userObj);

            var authUser = new AuthUser();
            authUser.Uuid = userObj.GetString("id");
            authUser.Username = userObj.GetString("username");
            authUser.Nickname = userObj.GetString("name");
            authUser.Avatar = userObj.GetString("avatar_url");
            authUser.Blog = userObj.GetString("web_url");
            authUser.Company = userObj.GetString("organization");
            authUser.Location = userObj.GetString("location");
            authUser.Email = userObj.GetString("email");
            authUser.Remark = userObj.GetString("bio");
            authUser.Gender = AuthUserGender.UNKNOWN;

            authUser.Token = authToken;
            authUser.Source = source.GetName();
            authUser.OriginalUser = userObj;
            authUser.OriginalUserStr = response;
            return authUser;
        }

        /// <summary>
        /// 返回带{@code state}参数的授权url，授权回调时会带上这个{@code state}
        /// </summary>
        /// <param name="state">验证授权流程的参数，可以防止csrf</param>
        /// <returns>返回授权地址</returns>
        public override string Authorize(string state)
        {
            return UrlBuilder.FromBaseUrl(source.Authorize())
                .QueryParam("response_type", "code")
                .QueryParam("client_id", config.ClientId)
                .QueryParam("redirect_uri", config.RedirectUri)
                .QueryParam("state", GetRealState(state))
                .QueryParam("scope", config.Scope.IsNullOrWhiteSpace() ? "read_user+openid+profile+email" : config.Scope)
                .Build();
        }

        /// <summary>
        /// 校验请求结果
        /// </summary>
        /// <param name="dic">请求结果</param>
        /// <exception cref="Exception">如果请求结果正常，则返回Exception</exception>
        private void CheckResponse(Dictionary<string, object> dic)
        {
            if (dic.ContainsKey("error"))
            {
                throw new Exception($"{dic.GetString("error_description")}");
            }
            // user 验证异常
            if (dic.ContainsKey("message"))
            {
                throw new Exception($"{dic.GetString("message")}");
            }
        }

    }
}