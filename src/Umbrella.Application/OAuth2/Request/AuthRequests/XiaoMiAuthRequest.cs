using System;
using Umbrella.Enums;
using Umbrella.OAuth2.Cache;
using Umbrella.OAuth2.Config;
using Umbrella.OAuth2.Enums;
using Umbrella.OAuth2.Models;
using Umbrella.OAuth2.Utils;

namespace Umbrella.OAuth2.Request
{
    public class XiaoMiAuthRequest : DefaultAuthRequest
    {
        private static readonly string PREFIX = "&&&START&&&";
        public XiaoMiAuthRequest(ClientConfig config) : base(config, new XiaoMiAuthSource())
        {
        }

        public XiaoMiAuthRequest(ClientConfig config, IAuthStateCache authStateCache)
            : base(config, new XiaoMiAuthSource(), authStateCache)
        {
        }

        protected override AuthToken GetAccessToken(AuthCallback authCallback)
        {
            return GetToken(AccessTokenUrl(authCallback.Code));
        }

        private AuthToken GetToken(string AccessTokenUrl)
        {
            string response = HttpUtils.RequestGet(AccessTokenUrl);
            string jsonStr = response.Replace(PREFIX, "");
            var AccessTokenObject = jsonStr.ParseObject();

            if (AccessTokenObject.ContainsKey("error"))
            {
                throw new Exception(AccessTokenObject.GetString("error_description"));
            }

            var authToken = new AuthToken();
            authToken.AccessToken = AccessTokenObject.GetString("access_token");
            authToken.refreshToken = AccessTokenObject.GetString("refresh_token");
            authToken.tokenType = AccessTokenObject.GetString("token_type");
            authToken.expireIn = AccessTokenObject.GetInt32("expires_in");
            authToken.scope = AccessTokenObject.GetString("scope");

            authToken.openId = AccessTokenObject.GetString("openId");
            authToken.macAlgorithm = AccessTokenObject.GetString("mac_algorithm");
            authToken.macKey = AccessTokenObject.GetString("mac_key");

            return authToken;
        }

        protected override AuthUser GetUserInfo(AuthToken authToken)
        {
            // 获取用户信息
            string userResponse = DoGetUserInfo(authToken);

            var userProfile = userResponse.ParseObject();
            if ("error".Equals(userProfile.GetString("result"), StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception(userProfile.GetString("description"));
            }

            var userObj = userProfile.GetString("data").ParseObject();

            var authUser = new AuthUser();
            authUser.Uuid = userObj.GetString("id");
            authUser.Username = userObj.GetString("miliaoNick");
            authUser.Nickname = userObj.GetString("miliaoNick");
            authUser.Avatar = userObj.GetString("miliaoIcon");
            authUser.Email = userObj.GetString("mail");
            authUser.Gender = AuthUserGender.UNKNOWN;

            authUser.Token = authToken;
            authUser.Source = source.GetName();
            authUser.OriginalUser = userObj;
            authUser.OriginalUserStr = userResponse;
            //return authUser;

            // 获取用户邮箱手机号等信息
            string emailPhoneUrl = $"{{https://open.account.xiaomi.com/user/phoneAndEmail}}?clientId={config.ClientId}&token={authToken.AccessToken}";

            string emailResponse = HttpUtils.RequestGet(emailPhoneUrl);
            var userEmailPhone = emailResponse.ParseObject();
            if (!"error".Equals(userEmailPhone.GetString("result"), StringComparison.OrdinalIgnoreCase))
            {
                var emailPhone = userEmailPhone.GetString("data").ParseObject();
                authUser.Email = emailPhone.GetString("email");
            }
            else
            {
                //Log.warn("小米开发平台暂时不对外开放用户手机及邮箱信息的获取");
            }

            return authUser;
        }

        /// <summary>
        /// 刷新access token （续期）
        /// </summary>
        /// <param name="authToken">登录成功后返回的Token信息</param>
        /// <returns></returns>
        public override AuthResponse Refresh(AuthToken authToken)
        {
            var token = GetToken(RefreshTokenUrl(authToken.refreshToken));
            return new AuthResponse(AuthResponseStatus.SUCCESS.GetCode(), AuthResponseStatus.SUCCESS.GetDesc(), token);
        }

        /// <summary>
        /// 返回带{@code state}参数的授权url，授权回调时会带上这个{@code state}
        /// </summary>
        /// <param name="state">验证授权流程的参数，可以防止csrf</param>
        /// <returns>返回授权地址</returns>
        public override string Authorize(String state)
        {
            return UrlBuilder.FromBaseUrl(source.Authorize())
                .QueryParam("response_type", "code")
                .QueryParam("client_id", config.ClientId)
                .QueryParam("redirect_uri", config.RedirectUri)
                .QueryParam("scope", config.Scope.IsNullOrWhiteSpace() ? "user/profile%20user/openIdV2%20user/phoneAndEmail" : config.Scope)
                .QueryParam("skip_confirm", "false")
                .QueryParam("state", GetRealState(state))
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
                .QueryParam("clientId", config.ClientId)
                .QueryParam("token", authToken.AccessToken)
                .Build();
        }

    }
}