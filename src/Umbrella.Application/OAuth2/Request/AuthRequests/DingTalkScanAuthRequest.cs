using System;
using DingTalk.Api;
using DingTalk.Api.Request;
using DingTalk.Api.Response;
using Newtonsoft.Json;
using Umbrella.OAuth2.Cache;
using Umbrella.OAuth2.Config;
using Umbrella.OAuth2.Enums;
using Umbrella.OAuth2.Models;
using Umbrella.OAuth2.Utils;

namespace Umbrella.OAuth2.Request
{
    public class DingTalkScanAuthRequest : DefaultAuthRequest
    {
        public DingTalkScanAuthRequest(ClientConfig config) : base(config, new DingTalkScanAuthSource())
        {
        }

        public DingTalkScanAuthRequest(ClientConfig config, IAuthStateCache authStateCache)
            : base(config, new DingTalkScanAuthSource(), authStateCache)
        {
        }


        protected override AuthToken GetAccessToken(AuthCallback authCallback)
        {
            var authToken = new AuthToken();
            authToken.accessCode = authCallback.Code;
            return authToken;
        }

        protected override AuthUser GetUserInfo(AuthToken authToken)
        {
            var client = new DefaultDingTalkClient(source.UserInfo());
            OapiSnsGetuserinfoBycodeRequest req = new OapiSnsGetuserinfoBycodeRequest();
            req.TmpAuthCode = authToken.accessCode;
            OapiSnsGetuserinfoBycodeResponse response = client.Execute(req, config.ClientId, config.ClientSecret);

            if (response.IsError)
            {
                throw new Exception(response.Errmsg);
            }
            var userObj = response.UserInfo;

            authToken.openId = userObj.Openid;
            authToken.unionId = userObj.Unionid;

            var authUser = new AuthUser();
            authUser.Uuid = userObj.Unionid;
            authUser.Username = userObj.Nick;
            authUser.Nickname = userObj.Nick;
            authUser.Gender = AuthUserGender.UNKNOWN;

            authUser.Token = authToken;
            authUser.Source = source.GetName();
            authUser.OriginalUser = response;
            authUser.OriginalUserStr = JsonConvert.SerializeObject(response);
            return authUser;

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
                .QueryParam("appid", config.ClientId)
                .QueryParam("scope", config.Scope.IsNullOrWhiteSpace() ? "snsapi_login" : config.Scope)
                .QueryParam("redirect_uri", config.RedirectUri)
                .QueryParam("state", GetRealState(state))
                .Build();
        }

    }
}