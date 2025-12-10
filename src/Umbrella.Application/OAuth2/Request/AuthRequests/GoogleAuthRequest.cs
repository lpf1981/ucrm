using System;
using System.Collections.Generic;
using Umbrella.OAuth2.Cache;
using Umbrella.OAuth2.Config;
using Umbrella.OAuth2.Enums;
using Umbrella.OAuth2.Models;
using Umbrella.OAuth2.Utils;

namespace Umbrella.OAuth2.Request
{
    public class GoogleAuthRequest : DefaultAuthRequest
    {
        public GoogleAuthRequest(ClientConfig config) : base(config, new GoogleAuthSource())
        {
        }

        public GoogleAuthRequest(ClientConfig config, IAuthStateCache authStateCache)
            : base(config, new GoogleAuthSource(), authStateCache)
        {
        }
        protected override AuthToken GetAccessToken(AuthCallback authCallback)
        {
            var response = DoPostAuthorizationCode(authCallback.Code);
            var AccessTokenObject = response.ParseObject();
            this.CheckResponse(AccessTokenObject);

            var authToken = new AuthToken();
            authToken.AccessToken = AccessTokenObject.GetString("access_token");
            authToken.expireIn = AccessTokenObject.GetInt32("expires_in");
            authToken.idToken = AccessTokenObject.GetString("id_token");
            authToken.tokenType = AccessTokenObject.GetString("token_type");
            authToken.scope = AccessTokenObject.GetString("scope");

            return authToken;
        }

        protected override AuthUser GetUserInfo(AuthToken authToken)
        {
            var reqParams = new Dictionary<string, object>
            {
                { "Authorization", "Bearer " + authToken.AccessToken }
            };
            var response = HttpUtils.RequestPost(UserInfoUrl(authToken), null, reqParams);
            var userInfo = response;
            var userObj = userInfo.ParseObject();
            this.CheckResponse(userObj);

            var authUser = new AuthUser();
            authUser.Uuid = userObj.GetString("sub");
            authUser.Username = userObj.GetString("email");
            authUser.Nickname = userObj.GetString("name");
            authUser.Avatar = userObj.GetString("picture");
            authUser.Location = userObj.GetString("locale");
            authUser.Email = userObj.GetString("email");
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
                .QueryParam("scope", config.Scope.IsNullOrWhiteSpace() ? "openid%20email%20profile" : config.Scope)
                .QueryParam("redirect_uri", config.RedirectUri)
                .QueryParam("state", GetRealState(state))
                .Build();
        }

        /// <summary>
        /// 返回获取userInfo的url
        /// </summary>
        /// <param name="authToken">用户授权后的token</param>
        /// <returns>返回获取userInfo的url</returns>
        protected override string UserInfoUrl(AuthToken authToken)
        {
            return UrlBuilder.FromBaseUrl(source.UserInfo())
                .QueryParam("access_token", authToken.AccessToken)
                .Build();
        }

        /// <summary>
        /// 校验请求结果
        /// </summary>
        /// <param name="dic">请求结果</param>
        /// <exception cref="Exception"> 如果请求结果正常，则返回Exception</exception>
        private void CheckResponse(Dictionary<string, object> dic)
        {
            if (dic.ContainsKey("error") || dic.ContainsKey("error_description"))
            {
                throw new Exception($"{dic.GetString("error")}: {dic.GetString("error_description")}");
            }
        }
    }
}