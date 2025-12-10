using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Umbrella.Enums;
using Umbrella.OAuth2.Cache;
using Umbrella.OAuth2.Config;
using Umbrella.OAuth2.Enums;
using Umbrella.OAuth2.Models;
using Umbrella.OAuth2.Utils;

namespace Umbrella.OAuth2.Request
{
    public class MicrosoftAuthRequest : DefaultAuthRequest
    {
        public MicrosoftAuthRequest(ClientConfig config) : base(config, new MicrosoftAuthSource())
        {
        }

        public MicrosoftAuthRequest(ClientConfig config, IAuthStateCache authStateCache)
            : base(config, new MicrosoftAuthSource(), authStateCache)
        {
        }
        protected override AuthToken GetAccessToken(AuthCallback authCallback)
        {
            return getToken(AccessTokenUrl(authCallback.Code));
        }

        /// <summary>
        /// 获取token，适用于获取access_token和刷新token
        /// </summary>
        /// <param name="AccessTokenUrl">实际请求token的地址</param>
        /// <returns>token对象</returns>
        private AuthToken getToken(string AccessTokenUrl)
        {
            var reqParams = new Dictionary<string, object>
            {
                { "Host", "https://login.microsoftonline.com" },
                { "Content-Type", "application/x-www-form-urlencoded" },
            };

            var reqParamDic = GlobalAuthUtil.ParseUrlObject(AccessTokenUrl);
            var response = HttpUtils.RequestPost(AccessTokenUrl, JsonConvert.SerializeObject(reqParamDic), reqParams);
            var AccessTokenObject = response.ParseObject();

            this.CheckResponse(AccessTokenObject);

            var authToken = new AuthToken();
            authToken.AccessToken = AccessTokenObject.GetString("access_token");
            authToken.tokenType = AccessTokenObject.GetString("token_type");
            authToken.expireIn = AccessTokenObject.GetInt32("expires_in");
            authToken.refreshToken = AccessTokenObject.GetString("refresh_token");
            authToken.scope = AccessTokenObject.GetString("scope");

            return authToken;
        }


        protected override AuthUser GetUserInfo(AuthToken authToken)
        {
            var token = authToken.AccessToken;
            var tokenType = authToken.tokenType;
            var jwt = tokenType + " " + token;
            var reqParams = new Dictionary<string, object>
            {
                { "Authorization", jwt },
            };

            var response = HttpUtils.RequestGet(UserInfoUrl(authToken), reqParams);
            var userObj = response.ParseObject();
            this.CheckResponse(userObj);

            var authUser = new AuthUser();
            authUser.Uuid = userObj.GetString("id");
            authUser.Username = userObj.GetString("userPrincipalName");
            authUser.Nickname = userObj.GetString("displayName");
            authUser.Location = userObj.GetString("officeLocation");
            authUser.Email = userObj.GetString("mail");
            authUser.Gender = AuthUserGender.UNKNOWN;

            authUser.Token = authToken;
            authUser.Source = source.GetName();
            authUser.OriginalUser = userObj;
            authUser.OriginalUserStr = response;
            return authUser;
        }

        /// <summary>
        /// 刷新access token （续期）
        /// </summary>
        /// <param name="authToken">登录成功后返回的Token信息</param>
        /// <returns></returns>
        public override AuthResponse Refresh(AuthToken authToken)
        {
            var token = getToken(RefreshTokenUrl(authToken.refreshToken));
            return new AuthResponse(AuthResponseStatus.SUCCESS.GetCode(), AuthResponseStatus.SUCCESS.GetDesc(), token);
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
                .QueryParam("response_mode", "query")
                .QueryParam("scope", "offline_access%20" + (config.Scope.IsNullOrWhiteSpace() ? "user.read%20mail.read" : config.Scope))
                .QueryParam("state", GetRealState(state))
                .Build();
        }

        /// <summary>
        /// 返回获取AccessToken的url
        /// </summary>
        /// <param name="code">授权code</param>
        /// <returns>返回获取AccessToken的url</returns>
        protected override string AccessTokenUrl(string code)
        {
            return UrlBuilder.FromBaseUrl(source.AccessToken())
                .QueryParam("code", code)
                .QueryParam("client_id", config.ClientId)
                .QueryParam("client_secret", config.ClientSecret)
                .QueryParam("grant_type", "authorization_code")
                .QueryParam("scope", config.Scope.IsNullOrWhiteSpace() ? "user.read%20mail.read" : config.Scope)
                .QueryParam("redirect_uri", config.RedirectUri)
                .Build();
        }

        /// <summary>
        /// 返回获取userInfo的url
        /// </summary>
        /// <param name="authToken">用户授权后的token</param>
        /// <returns>返回获取userInfo的url</returns>
        protected override string UserInfoUrl(AuthToken authToken)
        {
            return UrlBuilder.FromBaseUrl(source.UserInfo()).Build();
        }

        /// <summary>
        /// 返回获取AccessToken的url
        /// </summary>
        /// <param name="refreshToken">用户授权后的token</param>
        /// <returns>返回获取AccessToken的url</returns>
        protected override string RefreshTokenUrl(string refreshToken)
        {
            return UrlBuilder.FromBaseUrl(source.Refresh())
                .QueryParam("client_id", config.ClientId)
                .QueryParam("client_secret", config.ClientSecret)
                .QueryParam("refresh_token", refreshToken)
                .QueryParam("grant_type", "refresh_token")
                .QueryParam("scope", config.Scope.IsNullOrWhiteSpace() ? "user.read%20mail.read" : config.Scope)
                .QueryParam("redirect_uri", config.RedirectUri)
                .Build();
        }

        /// <summary>
        /// 检查响应内容是否正确
        /// </summary>
        /// <param name="dic"></param>
        /// <exception cref="Exception">请求响应内容</exception>
        private void CheckResponse(Dictionary<string, object> dic)
        {
            if (dic.ContainsKey("error"))
            {
                throw new Exception(dic.GetString("error_description"));
            }
        }
    }
}