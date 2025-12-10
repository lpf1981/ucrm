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
    public class WeChatEnterpriseAuthRequest : DefaultAuthRequest
    {
        public WeChatEnterpriseAuthRequest(ClientConfig config) : base(config, new WechatEnterpriseAuthSource())
        {
        }

        public WeChatEnterpriseAuthRequest(ClientConfig config, IAuthStateCache authStateCache)
            : base(config, new WechatEnterpriseAuthSource(), authStateCache)
        {
        }

        /// <summary>
        /// 微信的特殊性，此时返回的信息同时包含 openid 和 access_token
        /// </summary>
        /// <param name="authCallback">回调返回的参数</param>
        /// <returns>所有信息</returns>
        protected override AuthToken GetAccessToken(AuthCallback authCallback)
        {
            string response = DoGetAuthorizationCode(AccessTokenUrl(authCallback.Code));
            var jsonObj = response.ParseObject();

            this.CheckResponse(jsonObj);

            var authToken = new AuthToken();
            authToken.AccessToken = jsonObj.GetString("access_token");
            authToken.expireIn = jsonObj.GetInt32("expires_in");
            authToken.code = authCallback.Code;

            return authToken;
        }

        protected override AuthUser GetUserInfo(AuthToken authToken)
        {
            string response = DoGetUserInfo(authToken);
            var jsonObj = response.ParseObject();
            this.CheckResponse(jsonObj);

            // 返回 OpenId 或其他，均代表非当前企业用户，不支持
            if (!jsonObj.ContainsKey("UserId"))
            {
                throw new Exception(AuthResponseStatus.UNIDENTIFIED_PLATFORM.GetDesc());
            }
            string userId = jsonObj.GetString("UserId");
            string userDetailResponse = GetUserDetail(authToken.AccessToken, userId);
            var userDetailObj = userDetailResponse.ParseObject();
            this.CheckResponse(userDetailObj);

            var authUser = new AuthUser();
            authUser.Username = userDetailObj.GetString("name");
            authUser.Nickname = userDetailObj.GetString("alias");
            authUser.Avatar = userDetailObj.GetString("avatar");
            authUser.Location = userDetailObj.GetString("address");
            authUser.Email = userDetailObj.GetString("email");
            authUser.Uuid = userDetailObj.GetString("userId");
            authUser.Token = authToken;
            authUser.Source = source.GetName();
            authUser.Gender = GlobalAuthUtil.GetWechatRealGender(userDetailObj.GetString("gender"));

            authUser.OriginalUser = userDetailObj;
            authUser.OriginalUserStr = response;
            return authUser;
        }

        /// <summary>
        /// 校验请求结果
        /// </summary>
        /// <param name="dic"></param>
        /// <exception cref="Exception">请求结果,如果请求结果正常，则返回JSONObject</exception>
        private void CheckResponse(Dictionary<string, object> dic)
        {
            if (dic.ContainsKey("errcode") && dic.GetInt32("errcode") != 0)
            {
                throw new Exception($"errcode: {dic.GetString("errcode")}, errmsg: {dic.GetString("errmsg")}");
            }
        }

        /// <summary>
        /// 返回带{@code state}参数的授权url，授权回调时会带上这个{@code state}
        /// 验证授权流程的参数，可以防止csrf
        /// </summary>
        /// <param name="state">返回授权地址</param>
        /// <returns></returns>
        public override string Authorize(string state)
        {
            return UrlBuilder.FromBaseUrl(source.Authorize())
                .QueryParam("appid", config.ClientId)
                .QueryParam("response_type", "code")
                .QueryParam("redirect_uri", config.RedirectUri)
                .QueryParam("scope", config.Scope.IsNullOrWhiteSpace() ? "snsapi_userinfo" : config.Scope)
                .QueryParam("state", GetRealState(state) + "#wechat_redirect")
                .Build();
        }

        /// <summary>
        /// 返回获取AccessToken的url
        /// </summary>
        /// <param name="code">授权码</param>
        /// <returns>返回获取AccessToken的url</returns>
        protected override string AccessTokenUrl(String code)
        {
            return UrlBuilder.FromBaseUrl(source.AccessToken())
                .QueryParam("corpid", config.ClientId)
                .QueryParam("corpsecret", config.ClientSecret)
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
                .QueryParam("code", authToken.code)
                .Build();
        }

        /// <summary>
        /// 用户详情
        /// </summary>
        /// <param name="AccessToken">AccessToken</param>
        /// <param name="userId">企业内用户id</param>
        /// <returns>用户详情</returns>
        private string GetUserDetail(string AccessToken, string userId)
        {
            string userDetailUrl = UrlBuilder.FromBaseUrl("https://qyapi.weixin.qq.com/cgi-bin/user/get")
                .QueryParam("access_token", AccessToken)
                .QueryParam("userid", userId)
                .Build();
            return HttpUtils.RequestGet(userDetailUrl);
        }
    }
}