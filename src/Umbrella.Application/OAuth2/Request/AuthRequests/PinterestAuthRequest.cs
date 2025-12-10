using System;
using System.Collections.Generic;
using Umbrella.OAuth2.Cache;
using Umbrella.OAuth2.Config;
using Umbrella.OAuth2.Enums;
using Umbrella.OAuth2.Models;
using Umbrella.OAuth2.Utils;

namespace Umbrella.OAuth2.Request
{
    public class PinterestAuthRequest : DefaultAuthRequest
    {
        public PinterestAuthRequest(ClientConfig config) : base(config, new PinterestAuthSource())
        {
        }

        public PinterestAuthRequest(ClientConfig config, IAuthStateCache authStateCache)
            : base(config, new PinterestAuthSource(), authStateCache)
        {
        }

        protected override AuthToken GetAccessToken(AuthCallback authCallback)
        {
            var response = DoPostAuthorizationCode(authCallback.Code);
            var AccessTokenObject = response.ParseObject();
            this.CheckResponse(AccessTokenObject);

            var authToken = new AuthToken
            {
                AccessToken = AccessTokenObject.GetString("access_token"),
                tokenType = AccessTokenObject.GetString("token_type"),
                code = authCallback.Code
            };

            return authToken;
        }


        protected override AuthUser GetUserInfo(AuthToken authToken)
        {
            string userinfoUrl = UserInfoUrl(authToken);
            var response = HttpUtils.RequestGet(userinfoUrl);
            var responseObj = response.ParseObject();
            this.CheckResponse(responseObj);

            var userObj = responseObj.GetString("data").ParseObject();

            var authUser = new AuthUser();
            authUser.Uuid = userObj.GetString("id");
            authUser.Username = userObj.GetString("username");
            authUser.Nickname = userObj.GetString("first_name") + userObj.GetString("last_name");
            authUser.Avatar = GetAvatarUrl(userObj);
            authUser.Remark = userObj.GetString("bio");
            authUser.Gender = AuthUserGender.UNKNOWN;
            authUser.Token = authToken;
            authUser.Source = source.GetName();
            authUser.OriginalUser = responseObj;
            authUser.OriginalUserStr = response;
            return authUser;
        }


        private string GetAvatarUrl(Dictionary<string, object> userObj)
        {
            // image is a map data structure
            var jsonObject = userObj.GetString("image").ParseObject();
            if (jsonObject.Count == 0)
            {
                return null;
            }
            return jsonObject.GetString("60x60").ParseObject().GetString("url");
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
                .QueryParam("scope", config.Scope.IsNullOrWhiteSpace() ? "read_public" : config.Scope)
                .QueryParam("state", GetRealState(state))
                .Build();
        }

        /// <summary>
        /// 返回获取userInfo的url
        /// </summary>
        /// <param name="authToken">token</param>
        /// <returns>返回获取userInfo的url</returns>
        protected override string UserInfoUrl(AuthToken authToken)
        {
            return UrlBuilder.FromBaseUrl(source.UserInfo())
                .QueryParam("access_token", authToken.AccessToken)
                .QueryParam("fields", "id,username,first_name,last_name,bio,image")
                .Build();
        }

        /// <summary>
        /// 检查响应内容是否正确
        /// </summary>
        /// <param name="dic"></param>
        /// <exception cref="Exception">请求响应内容</exception>
        private void CheckResponse(Dictionary<string, object> dic)
        {
            if (dic.ContainsKey("status") && "failure".Equals(dic.GetString("status")))
            {
                throw new Exception($"{dic.GetString("message")}");
            }
        }
    }
}