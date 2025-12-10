using System;
using System.Collections.Generic;
using Umbrella.OAuth2.Cache;
using Umbrella.OAuth2.Config;
using Umbrella.OAuth2.Models;
using Umbrella.Enums;
using Umbrella.OAuth2.Utils;
using Umbrella.OAuth2.Enums;

namespace Umbrella.OAuth2.Request
{
    public class GiteeAuthRequest : DefaultAuthRequest
    {
        public GiteeAuthRequest(ClientConfig config) : base(config, new GiteeAuthSource())
        {
        }

        public GiteeAuthRequest(ClientConfig config, IAuthStateCache authStateCache)
            : base(config, new GiteeAuthSource(), authStateCache)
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
            authToken.tokenType = AccessTokenObject.GetString("token_type");
            authToken.expireIn = AccessTokenObject.GetInt32("expires_in");
            authToken.scope = AccessTokenObject.GetString("scope");

            return authToken;
        }

        protected override AuthUser GetUserInfo(AuthToken authToken)
        {
            string response = DoGetUserInfo(authToken);
            var userObj = response.ParseObject();
            this.CheckResponse(userObj);

            var authUser = new AuthUser();
            authUser.Uuid = userObj.GetString("id");
            authUser.Username = userObj.GetString("login");
            authUser.Nickname = userObj.GetString("name");
            authUser.Avatar = userObj.GetString("avatar_url");
            authUser.Blog = userObj.GetString("blog");
            authUser.Company = userObj.GetString("company");
            authUser.Location = userObj.GetString("address");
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
        }
    }
}