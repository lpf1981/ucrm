using System;
using System.Collections.Generic;
using Umbrella.OAuth2.Cache;
using Umbrella.OAuth2.Config;
using Umbrella.OAuth2.Enums;
using Umbrella.OAuth2.Models;
using Umbrella.OAuth2.Utils;

namespace Umbrella.OAuth2.Request
{
    public class OschinaAuthRequest : DefaultAuthRequest
    {
        public OschinaAuthRequest(ClientConfig config) : base(config, new OschinaAuthSource())
        {
        }

        public OschinaAuthRequest(ClientConfig config, IAuthStateCache authStateCache)
            : base(config, new OschinaAuthSource(), authStateCache)
        {
        }

        protected override AuthToken GetAccessToken(AuthCallback authCallback)
        {
            string response = DoPostAuthorizationCode(authCallback.Code);
            var AccessTokenObject = response.ParseObject();
            this.CheckResponse(AccessTokenObject);

            var authToken = new AuthToken();
            authToken.AccessToken = AccessTokenObject.GetString("access_token");
            authToken.refreshToken = AccessTokenObject.GetString("refresh_token");
            authToken.uid = AccessTokenObject.GetString("uid");
            authToken.expireIn = AccessTokenObject.GetInt32("expires_in");
            authToken.code = authCallback.Code;
            return authToken;
        }

        protected override AuthUser GetUserInfo(AuthToken authToken)
        {
            string response = DoGetUserInfo(authToken);

            var userObj = response.ParseObject();
            this.CheckResponse(userObj);

            var authUser = new AuthUser();
            authUser.Uuid = userObj.GetString("id");
            authUser.Username = userObj.GetString("name");
            authUser.Nickname = userObj.GetString("name");
            authUser.Avatar = userObj.GetString("avatar");
            authUser.Blog = userObj.GetString("url");
            authUser.Location = userObj.GetString("location");
            authUser.Email = userObj.GetString("email");
            authUser.Gender = GlobalAuthUtil.GetRealGender(userObj.GetString("gender"));

            authUser.Token = authToken;
            authUser.Source = source.GetName();
            authUser.OriginalUser = userObj;
            authUser.OriginalUserStr = response;
            return authUser;
        }

        /// <summary>
        /// 返回获取AccessToken的url
        /// </summary>
        /// <param name="code">授权回调时带回的授权码</param>
        /// <returns>返回获取AccessToken的url</returns>
        protected override string AccessTokenUrl(string code)
        {
            return UrlBuilder.FromBaseUrl(source.AccessToken())
                .QueryParam("code", code)
                .QueryParam("client_id", config.ClientId)
                .QueryParam("client_secret", config.ClientSecret)
                .QueryParam("grant_type", "authorization_code")
                .QueryParam("redirect_uri", config.RedirectUri)
                .QueryParam("dataType", "json")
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
                .QueryParam("dataType", "json")
                .Build();
        }

        /// <summary>
        /// 校验请求结果
        /// </summary>
        /// <param name="dic"></param>
        /// <exception cref="Exception">请求结果,如果请求结果正常，则返回Exception</exception>
        private void CheckResponse(Dictionary<string, object> dic)
        {
            if (dic.ContainsKey("error"))
            {
                throw new Exception($"{dic.GetString("error_description")}");
            }
        }
    }
}