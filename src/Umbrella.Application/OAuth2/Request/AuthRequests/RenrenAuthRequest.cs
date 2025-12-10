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
    public class RenrenAuthRequest : DefaultAuthRequest
    {
        public RenrenAuthRequest(ClientConfig config) : base(config, new RenrenAuthSource())
        {
        }

        public RenrenAuthRequest(ClientConfig config, IAuthStateCache authStateCache)
            : base(config, new RenrenAuthSource(), authStateCache)
        {
        }

        protected override AuthToken GetAccessToken(AuthCallback authCallback)
        {
            return this.GetToken(AccessTokenUrl(authCallback.Code));
        }

        protected override AuthUser GetUserInfo(AuthToken authToken)
        {
            var response = DoGetUserInfo(authToken);
            var userObj = response.ParseObject().GetJSONObject("response");

            var authUser = new AuthUser();
            authUser.Uuid = userObj.GetString("id");
            authUser.Username = userObj.GetString("name");
            authUser.Nickname = userObj.GetString("name");
            authUser.Avatar = getAvatarUrl(userObj);
            authUser.Company = getCompany(userObj);
            authUser.Gender = getGender(userObj);

            authUser.Token = authToken;
            authUser.Source = source.GetName();
            authUser.OriginalUser = userObj;
            authUser.OriginalUserStr = response;
            return authUser;
        }

        public override AuthResponse Refresh(AuthToken authToken)
        {
            var token = GetToken(this.RefreshTokenUrl(authToken.refreshToken));
            return new AuthResponse(AuthResponseStatus.SUCCESS.GetCode(), AuthResponseStatus.SUCCESS.GetDesc(), token);
        }

        private AuthToken GetToken(string url)
        {
            var response = HttpUtils.RequestPost(url);
            var jsonObject = response.ParseObject();
            if (jsonObject.ContainsKey("error"))
            {
                throw new Exception("Failed to get token from Renren: " + jsonObject);
            }

            var authToken = new AuthToken();
            authToken.AccessToken = jsonObject.GetString("access_token");
            authToken.tokenType = jsonObject.GetString("token_type");
            authToken.expireIn = jsonObject.GetInt32("expires_in");
            authToken.refreshToken = jsonObject.GetString("refresh_token");
            authToken.openId = jsonObject.GetJSONObject("user").GetString("id");

            return authToken;
        }

        private string getAvatarUrl(Dictionary<string, object> userObj)
        {
            var jsonArray = userObj.GetJSONArray("avatar");
            if (jsonArray.Count == 0)
            {
                return null;
            }
            return jsonArray[0].GetString("url");
        }

        private AuthUserGender getGender(Dictionary<string, object> userObj)
        {
            var basicInformation = userObj.GetJSONObject("basicInformation");
            if (basicInformation.Count == 0)
            {
                return AuthUserGender.UNKNOWN;
            }
            return GlobalAuthUtil.GetRealGender(basicInformation.GetString("sex"));
        }

        private string getCompany(Dictionary<string, object> userObj)
        {
            var jsonArray = userObj.GetJSONArray("work");
            if (jsonArray.Count == 0)
            {
                return null;
            }
            return jsonArray[0].GetString("name");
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
                .QueryParam("userId", authToken.openId)
                .Build();
        }

        public override string Authorize(string state)
        {
            return UrlBuilder.FromBaseUrl(source.Authorize())
                .QueryParam("response_type", "code")
                .QueryParam("client_id", config.ClientId)
                .QueryParam("redirect_uri", config.RedirectUri)
                .QueryParam("state", GetRealState(state))
                .QueryParam("display", "page")
                .Build();
        }
    }
}