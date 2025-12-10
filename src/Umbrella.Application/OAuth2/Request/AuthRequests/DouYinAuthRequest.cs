using System;
using System.Collections.Generic;
using Umbrella.OAuth2.Cache;
using Umbrella.OAuth2.Config;
using Umbrella.OAuth2.Enums;
using Umbrella.OAuth2.Models;
using Umbrella.OAuth2.Utils;
using Umbrella.Enums;

namespace Umbrella.OAuth2.Request
{
    public class DouyinAuthRequest : DefaultAuthRequest
    {
        public DouyinAuthRequest(ClientConfig config) : base(config, new DouyinAuthSource())
        {
        }

        public DouyinAuthRequest(ClientConfig config, IAuthStateCache authStateCache)
            : base(config, new DouyinAuthSource(), authStateCache)
        {
        }

        protected override AuthToken GetAccessToken(AuthCallback authCallback)
        {
            return this.getToken(AccessTokenUrl(authCallback.Code));
        }

        protected override AuthUser GetUserInfo(AuthToken authToken)
        {
            string response = DoGetUserInfo(authToken);
            var userInfoObject = response.ParseObject();
            this.CheckResponse(userInfoObject);
            var userObj = userInfoObject.GetString("data").ParseObject();

            var location = $"{userObj.GetString("country")}-{userObj.GetString("province")}-{userObj.GetString("city")}";
            var authUser = new AuthUser();
            authUser.Uuid = userObj.GetString("union_id");
            authUser.Username = userObj.GetString("nickname");
            authUser.Nickname = userObj.GetString("nickname");
            authUser.Avatar = userObj.GetString("avatar");
            authUser.Location = location;
            authUser.Remark = userObj.GetString("description");
            authUser.Gender = GlobalAuthUtil.GetRealGender(userObj.GetString("gender"));

            authUser.Token = authToken;
            authUser.Source = source.GetName();
            authUser.OriginalUser = userObj;
            authUser.OriginalUserStr = response;
            return authUser;
        }

        public override AuthResponse Refresh(AuthToken oldToken)
        {
            var data = getToken(RefreshTokenUrl(oldToken.refreshToken));
            return new AuthResponse(AuthResponseStatus.SUCCESS.GetCode(), AuthResponseStatus.SUCCESS.GetDesc(), data);
        }


        /**
         * 获取token，适用于获取access_token和刷新token
         *
         * @param AccessTokenUrl 实际请求token的地址
         * @return token对象
         */
        private AuthToken getToken(string AccessTokenUrl)
        {
            var response = HttpUtils.RequestPost(AccessTokenUrl);
            string AccessTokenStr = response;
            var tokenObj = AccessTokenStr.ParseObject();
            this.CheckResponse(tokenObj);
            var AccessTokenObject = tokenObj.GetString("data").ParseObject();

            var authToken = new AuthToken
            {
                AccessToken = AccessTokenObject.GetString("access_token"),
                openId = AccessTokenObject.GetString("open_id"),
                expireIn = AccessTokenObject.GetInt32("token_type"),
                refreshToken = AccessTokenObject.GetString("refresh_token"),
                scope = AccessTokenObject.GetString("scope")
            };

            return authToken;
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
                .QueryParam("client_key", config.ClientId)
                .QueryParam("redirect_uri", config.RedirectUri)
                .QueryParam("scope", config.Scope.IsNullOrWhiteSpace() ? "user_info" : config.Scope)
                .QueryParam("state", GetRealState(state))
                .Build();
        }

        /// <summary>
        /// 返回获取AccessToken的url
        /// </summary>
        /// <param name="code">oauth的授权码</param>
        /// <returns>返回获取AccessToken的url</returns>
        protected override string AccessTokenUrl(string code)
        {
            return UrlBuilder.FromBaseUrl(source.AccessToken())
                .QueryParam("code", code)
                .QueryParam("client_key", config.ClientId)
                .QueryParam("client_secret", config.ClientSecret)
                .QueryParam("grant_type", "authorization_code")
                .Build();
        }

        /// <summary>
        /// 返回获取userInfo的url
        /// </summary>
        /// <param name="authToken">oauth返回的token</param>
        /// <returns>返回获取userInfo的url</returns>
        protected override string UserInfoUrl(AuthToken authToken)
        {
            return UrlBuilder.FromBaseUrl(source.UserInfo())
                .QueryParam("access_token", authToken.AccessToken)
                .QueryParam("open_id", authToken.openId)
                .Build();
        }

        /// <summary>
        /// 返回获取AccessToken的url
        /// </summary>
        /// <param name="refreshToken">oauth返回的refreshtoken</param>
        /// <returns>返回获取AccessToken的url</returns>
        protected override string RefreshTokenUrl(string refreshToken)
        {
            return UrlBuilder.FromBaseUrl(source.Refresh())
                .QueryParam("client_key", config.ClientId)
                .QueryParam("refresh_token", refreshToken)
                .QueryParam("grant_type", "refresh_token")
                .Build();
        }

        /// <summary>
        /// 校验请求结果
        /// </summary>
        /// <param name="dic">请求结果</param>
        /// <exception cref="Exception">如果请求结果正常，则返回Exception</exception>
        private void CheckResponse(Dictionary<string, object> dic)
        {
            string message = dic.GetString("message");
            var data = dic.GetString("data").ParseObject();
            int errorCode = data.GetInt32("error_code");
            if ("error".Equals(message) || errorCode != 0)
            {
                throw new Exception(data.GetString("description"));
            }
        }
    }
}