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
    public class KujialeAuthRequest : DefaultAuthRequest
    {
        public KujialeAuthRequest(ClientConfig config) : base(config, new KujialeAuthSource())
        {
        }

        public KujialeAuthRequest(ClientConfig config, IAuthStateCache authStateCache)
            : base(config, new KujialeAuthSource(), authStateCache)
        {
        }

        /// <summary>
        /// 返回带{@code state}参数的授权url，授权回调时会带上这个{@code state}
        /// 默认只向用户请求用户信息授权
        /// </summary>
        /// <param name="state">验证授权流程的参数，可以防止csrf</param>
        /// <returns>返回授权地址</returns>
        public override string Authorize(string state)
        {
            var urlBuilder = UrlBuilder.FromBaseUrl(source.Authorize())
               .QueryParam("response_type", "code")
               .QueryParam("client_id", config.ClientId)
               .QueryParam("redirect_uri", config.RedirectUri)
               .QueryParam("state", GetRealState(state))
               .QueryParam("scope", config.Scope.IsNullOrWhiteSpace() ? "get_user_info" : config.Scope)
               .Build();
            return urlBuilder;
        }

        protected override AuthToken GetAccessToken(AuthCallback authCallback)
        {
            var response = DoPostAuthorizationCode(authCallback.Code);
            return getAuthToken(response);
        }

        private AuthToken getAuthToken(string response)
        {
            var AccessTokenObject = response.ParseObject();
            this.CheckResponse(AccessTokenObject);

            var resultObject = AccessTokenObject.GetJSONObject("d");

            var authToken = new AuthToken();
            authToken.AccessToken = resultObject.GetString("AccessToken");
            authToken.refreshToken = resultObject.GetString("refreshToken");
            authToken.expireIn = resultObject.GetInt32("expiresIn");
            return authToken;
        }


        protected override AuthUser GetUserInfo(AuthToken authToken)
        {
            string openId = this.getOpenId(authToken);

            var userInfoUrl = UrlBuilder.FromBaseUrl(source.UserInfo())
                .QueryParam("access_token", authToken.AccessToken)
                .QueryParam("open_id", openId)
                .Build();

            var response = HttpUtils.RequestGet(userInfoUrl);
            var resObj = response.ParseObject();
            this.CheckResponse(resObj);

            var userObj = resObj.GetJSONObject("d");

            var authUser = new AuthUser();
            authUser.Uuid = userObj.GetString("openId");
            authUser.Username = userObj.GetString("userName");
            authUser.Nickname = userObj.GetString("userName");
            authUser.Avatar = userObj.GetString("avatar");
            authUser.Gender = AuthUserGender.UNKNOWN;

            authUser.Token = authToken;
            authUser.Source = source.GetName();
            authUser.OriginalUser = resObj;
            authUser.OriginalUserStr = response;
            return authUser;
        }

        /// <summary>
        /// 获取酷家乐的openId，此id在当前client范围内可以唯一识别授权用户
        /// </summary>
        /// <param name="authToken">通过{@link AuthKujialeRequest#GetAccessToken(AuthCallback)}获取到的{@code authToken}</param>
        /// <returns></returns>
        private string getOpenId(AuthToken authToken)
        {
            var openIdUrl = UrlBuilder.FromBaseUrl("https://oauth.kujiale.com/oauth2/auth/user")
                .QueryParam("access_token", authToken.AccessToken)
                .Build();
            var response = HttpUtils.RequestGet(openIdUrl);
            var AccessTokenObject = response.ParseObject();
            this.CheckResponse(AccessTokenObject);
            return AccessTokenObject.GetString("d");
        }

        public override AuthResponse Refresh(AuthToken authToken)
        {
            var refreshUrl = RefreshTokenUrl(authToken.refreshToken);
            var response = HttpUtils.RequestPost(refreshUrl);
            return new AuthResponse(AuthResponseStatus.SUCCESS.GetCode(), AuthResponseStatus.SUCCESS.GetDesc(), getAuthToken(response));
        }

        /// <summary>
        /// 校验请求结果
        /// </summary>
        /// <param name="dic"></param>
        /// <exception cref="Exception">请求结果,如果请求结果正常，则返回Exception</exception>
        private void CheckResponse(Dictionary<string, object> dic)
        {
            if (dic.Count == 0)
            {
                throw new Exception("请求所返回的数据为空!");
            }

            if (!"0".Equals(dic.GetString("c")))
            {
                throw new Exception($"{dic.GetString("m")}");
            }
        }
    }
}