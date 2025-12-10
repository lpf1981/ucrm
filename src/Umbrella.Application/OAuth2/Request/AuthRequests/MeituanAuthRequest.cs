using System;
using System.Collections.Generic;
using Umbrella.Enums;
using Umbrella.OAuth2.Cache;
using Umbrella.OAuth2.Config;
using Umbrella.OAuth2.Enums;
using Umbrella.OAuth2.Models;
using Umbrella.OAuth2.Utils;

namespace Umbrella.OAuth2.Request
{
    public class MeituanAuthRequest : DefaultAuthRequest
    {
        public MeituanAuthRequest(ClientConfig config) : base(config, new MeituanAuthSource())
        {
        }

        public MeituanAuthRequest(ClientConfig config, IAuthStateCache authStateCache)
            : base(config, new MeituanAuthSource(), authStateCache)
        {
        }
        protected override AuthToken GetAccessToken(AuthCallback authCallback)
        {
            var reqParams = new Dictionary<string, object>
            {
                { "app_id", config.ClientId },
                { "secret", config.ClientSecret },
                { "code", authCallback.Code },
                { "grant_type", "authorization_code" },
            };

            var response = HttpUtils.RequestFormPost(source.AccessToken(), reqParams.SpellParams());
            var AccessTokenObject = response.ParseObject();

            this.CheckResponse(AccessTokenObject);

            var authToken = new AuthToken
            {
                AccessToken = AccessTokenObject.GetString("access_token"),
                expireIn = AccessTokenObject.GetInt32("expires_in"),
                refreshToken = AccessTokenObject.GetString("refresh_token"),
                code = authCallback.Code
            };

            return authToken;
        }

        protected override AuthUser GetUserInfo(AuthToken authToken)
        {
            var reqParams = new Dictionary<string, object>
            {
                { "app_id", config.ClientId },
                { "secret", config.ClientSecret },
                { "access_token", authToken.AccessToken },
            };

            var response = HttpUtils.RequestFormPost(source.UserInfo(), reqParams.SpellParams());
            var userObj = response.ParseObject();

            this.CheckResponse(userObj);

            var authUser = new AuthUser
            {
                Uuid = userObj.GetString("openid"),
                Username = userObj.GetString("nickname"),
                Nickname = userObj.GetString("nickname"),
                Avatar = userObj.GetString("avatar"),
                Gender = AuthUserGender.UNKNOWN,
                Token = authToken,
                Source = source.GetName(),
                OriginalUser = userObj,
                OriginalUserStr = response
            };
            return authUser;
        }

        public override AuthResponse Refresh(AuthToken oldToken)
        {
            var reqParams = new Dictionary<string, object>
            {
                { "app_id", config.ClientId },
                { "secret", config.ClientSecret },
                { "refresh_token", oldToken.refreshToken },
                { "grant_type", "refresh_token" },
            };

            var response = HttpUtils.RequestFormPost(source.Refresh(), reqParams.SpellParams());
            var AccessTokenObject = response.ParseObject();

            this.CheckResponse(AccessTokenObject);

            var authToken = new AuthToken
            {
                AccessToken = AccessTokenObject.GetString("access_token"),
                refreshToken = AccessTokenObject.GetString("refresh_token"),
                expireIn = AccessTokenObject.GetInt32("expires_in")
            };

            return new AuthResponse(AuthResponseStatus.SUCCESS.GetCode(), AuthResponseStatus.SUCCESS.GetDesc(), authToken);
        }


        public override string Authorize(string state)
        {
            return UrlBuilder.FromBaseUrl(source.Authorize())
                .QueryParam("response_type", "code")
                .QueryParam("app_id", config.ClientId)
                .QueryParam("redirect_uri", config.RedirectUri)
                .QueryParam("state", GetRealState(state))
                .QueryParam("scope", config.Scope)
                .Build();
        }

        /// <summary>
        /// 校验请求结果
        /// </summary>
        /// <param name="dic"></param>
        /// <exception cref="Exception">请求结果,如果请求结果正常，则返回Exception</exception>
        private void CheckResponse(Dictionary<string, object> dic)
        {
            if (dic.ContainsKey("error_code"))
            {
                throw new Exception($"{dic.GetString("error_msg")}");
            }
        }
    }
}