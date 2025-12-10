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
    public class TeambitionAuthRequest : DefaultAuthRequest
    {
        public TeambitionAuthRequest(ClientConfig config) : base(config, new GithubAuthSource())
        {
        }

        public TeambitionAuthRequest(ClientConfig config, IAuthStateCache authStateCache)
            : base(config, new GithubAuthSource(), authStateCache)
        {
        }

        protected override AuthToken GetAccessToken(AuthCallback authCallback)
        {
            var reqHeaders = new Dictionary<string, object>
            {
                { "Content-Type", "application/x-www-form-urlencoded" },
            };
            var reqParams = new Dictionary<string, object>
            {
                { "client_id", config.ClientId },
                { "client_secret", config.ClientSecret },
                { "code", authCallback.Code },
                { "grant_type", "code" },
            };

            var response = HttpUtils.RequestPost(source.AccessToken(), reqParams.SpellParams(), reqHeaders);

            var AccessTokenObject = response.ParseObject();

            this.CheckResponse(AccessTokenObject);

            var authToken = new AuthToken();
            authToken.AccessToken = AccessTokenObject.GetString("access_token");
            authToken.refreshToken = AccessTokenObject.GetString("refresh_token");

            return authToken;
        }

        protected override AuthUser GetUserInfo(AuthToken authToken)
        {
            var AccessToken = authToken.AccessToken;
            var reqHeaders = new Dictionary<string, object>
            {
                { "Authorization", "OAuth2 " + AccessToken },
            };

            var response = HttpUtils.RequestGet(source.UserInfo(), reqHeaders);
            var userObj = response.ParseObject();

            this.CheckResponse(userObj);
            authToken.uid = userObj.GetString("_id");

            var authUser = new AuthUser();
            authUser.Uuid = userObj.GetString("_id");
            authUser.Username = userObj.GetString("name");
            authUser.Nickname = userObj.GetString("name");
            authUser.Avatar = userObj.GetString("avatarUrl");
            authUser.Blog = userObj.GetString("website");
            authUser.Location = userObj.GetString("location");
            authUser.Email = userObj.GetString("email");
            authUser.Gender = AuthUserGender.UNKNOWN;
            authUser.Token = authToken;
            authUser.Source = source.GetName();
            authUser.OriginalUser = userObj;
            authUser.OriginalUserStr = response;
            return authUser;
        }


        public override AuthResponse Refresh(AuthToken oldToken)
        {
            string uid = oldToken.uid;
            string refreshToken = oldToken.refreshToken;
            var reqHeaders = new Dictionary<string, object>
            {
                { "Content-Type", "application/x-www-form-urlencoded" },
            };
            var reqParams = new Dictionary<string, object>
            {
                { "_userId", uid },
                { "refresh_token", refreshToken },
            };

            var response = HttpUtils.RequestPost(source.Refresh(), reqParams.SpellParams(), reqHeaders);

            var refreshTokenObject = response.ParseObject();

            this.CheckResponse(refreshTokenObject);

            var authToken = new AuthToken();
            authToken.AccessToken = refreshTokenObject.GetString("access_token");
            authToken.refreshToken = refreshTokenObject.GetString("refresh_token");

            return new AuthResponse(AuthResponseStatus.SUCCESS.GetCode(), AuthResponseStatus.SUCCESS.GetDesc(), authToken);
        }

        /// <summary>
        /// 校验请求结果
        /// </summary>
        /// <param name="dic"></param>
        /// <exception cref="Exception">请求结果,如果请求结果正常，则返回Exception</exception>
        private void CheckResponse(Dictionary<string, object> dic)
        {
            if (dic.ContainsKey("message") && dic.ContainsKey("name"))
            {
                throw new Exception($"{dic.GetString("getString")}, {dic.GetString("name")}");
            }
        }
    }
}