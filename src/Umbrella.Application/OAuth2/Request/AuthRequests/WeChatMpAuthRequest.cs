using System;
using System.Collections.Generic;
using Umbrella.OAuth2.Cache;
using Umbrella.OAuth2.Config;
using Umbrella.OAuth2.Enums;
using Umbrella.OAuth2.Models;
using Umbrella.OAuth2.Utils;

namespace Umbrella.OAuth2.Request
{
    public partial class WeChatMpAuthRequest : DefaultAuthRequest
    {
        public WeChatMpAuthRequest(ClientConfig config) : base(config, new WechatMPAuthSource())
        {
        }

        public WeChatMpAuthRequest(ClientConfig config, IAuthStateCache authStateCache) : base(config, new WechatMPAuthSource(), authStateCache)
        {
        }

        /// <summary>
        /// 微信的特殊性，此时返回的信息同时包含 openid 和 access_token
        /// </summary>
        /// <param name="authCallback">回调返回的参数</param>
        /// <returns>所有信息</returns>
        protected override AuthToken GetAccessToken(AuthCallback authCallback)
        {
            return this.GetToken(AccessTokenUrl(authCallback.Code));
        }

        protected override AuthUser GetUserInfo(AuthToken authToken)
        {
            string openId = authToken.openId;

            string response = DoGetUserInfo(authToken);
            var jsonObj = response.ParseObject();

            this.CheckResponse(jsonObj);

            //string location = String.format("%s-%s-%s", object.getString("country"), object.getString("province"), object.getString("city"));
            string location = $"{jsonObj.GetString("country")}-{jsonObj.GetString("province")}-{jsonObj.GetString("city")}";
            if (jsonObj.ContainsKey("unionid"))
            {
                authToken.unionId = jsonObj.GetString("unionid");
            }

            var authUser = new AuthUser();

            authUser.Username = jsonObj.GetString("nickname");
            authUser.Nickname = jsonObj.GetString("nickname");
            authUser.Avatar = jsonObj.GetString("headimgurl");
            authUser.Location = location;
            authUser.Uuid = openId;
            authUser.Gender = GlobalAuthUtil.GetWechatRealGender(jsonObj.GetString("sex"));
            authUser.Token = authToken;
            authUser.Source = source.GetName();

            authUser.OriginalUser = jsonObj;
            authUser.OriginalUserStr = response;

            return authUser;
        }

        public override AuthResponse Refresh(AuthToken oldToken)
        {
            return new AuthResponse(Convert.ToInt32(AuthResponseStatus.SUCCESS), null, this.GetToken(RefreshTokenUrl(oldToken.refreshToken)));
        }

        /// <summary>
        /// 检查响应内容是否正确
        /// </summary>
        /// <param name="dic"></param>
        /// <exception cref="Exception">请求响应内容</exception>
        private void CheckResponse(Dictionary<string, object> dic)
        {
            if (dic.ContainsKey("errcode"))
            {
                throw new Exception($"errcode: {dic.GetString("errcode")}, errmsg: {dic.GetString("errmsg")}");
            }
        }

        /// <summary>
        /// 获取token，适用于获取access_token和刷新token
        /// </summary>
        /// <param name="AccessTokenUrl">实际请求token的地址</param>
        /// <returns>token对象</returns>
        private AuthToken GetToken(string AccessTokenUrl)
        {
            string response = HttpUtils.RequestGet(AccessTokenUrl);
            var AccessTokenObject = response.ParseObject();

            this.CheckResponse(AccessTokenObject);

            var authToken = new AuthToken();

            authToken.AccessToken = AccessTokenObject.GetString("access_token");
            authToken.refreshToken = AccessTokenObject.GetString("refresh_token");
            authToken.expireIn = AccessTokenObject.GetInt32("expires_in");
            authToken.openId = AccessTokenObject.GetString("openid");
            authToken.scope = AccessTokenObject.GetString("scope");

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
                .QueryParam("appid", config.ClientId)
                .QueryParam("redirect_uri", GlobalAuthUtil.UrlEncode(config.RedirectUri))
                .QueryParam("response_type", "code")
                .QueryParam("scope", config.Scope.IsNullOrWhiteSpace() ? "snsapi_userinfo" : config.Scope)
                .QueryParam("state", GetRealState(state) + "#wechat_redirect")
                .Build();
        }

        /// <summary>
        /// 返回获取AccessToken的url
        /// </summary>
        /// <param name="code">授权码</param>
        /// <returns>返回获取AccessToken的url</returns>
        protected override string AccessTokenUrl(string code)
        {
            return UrlBuilder.FromBaseUrl(source.AccessToken())
                .QueryParam("appid", config.ClientId)
                .QueryParam("secret", config.ClientSecret)
                .QueryParam("code", code)
                .QueryParam("grant_type", "authorization_code")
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
                .QueryParam("openid", authToken.openId)
                .QueryParam("lang", "zh_CN")
                .Build();
        }

        /// <summary>
        /// 返回获取userInfo的url
        /// </summary>
        /// <param name="refreshToken">GetAccessToken方法返回的refreshToken</param>
        /// <returns>返回获取userInfo的url</returns>
        protected override string RefreshTokenUrl(String refreshToken)
        {
            return UrlBuilder.FromBaseUrl(source.Refresh())
                .QueryParam("appid", config.ClientId)
                .QueryParam("grant_type", "refresh_token")
                .QueryParam("refresh_token", refreshToken)
                .Build();
        }
    }
}