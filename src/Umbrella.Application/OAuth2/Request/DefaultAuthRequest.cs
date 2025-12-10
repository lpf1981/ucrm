using System;
using Umbrella.OAuth2.Cache;
using Umbrella.OAuth2.Config;
using Umbrella.OAuth2.Enums;
using Umbrella.OAuth2.Models;
using Umbrella.OAuth2.Utils;

namespace Umbrella.OAuth2.Request
{
    public class DefaultAuthRequest : IAuthRequest
    {
        protected ClientConfig config;
        protected IAuthSource source;
        protected IAuthStateCache authStateCache { set; get; }

        public DefaultAuthRequest(ClientConfig config, IAuthSource source)
        {
            this.config = config;
            this.source = source;
            this.authStateCache = new DefaultAuthStateCache();
        }

        public DefaultAuthRequest(ClientConfig config, IAuthSource source, IAuthStateCache authStateCache)
        {
            this.config = config;
            this.source = source;
            this.authStateCache = authStateCache;
        }

        public virtual AuthResponse Refresh(AuthToken authToken)
        {
            throw new System.NotImplementedException();
        }

        public virtual AuthResponse Revoke(AuthToken authToken)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        ///  获取access token
        /// </summary>
        /// <param name="authCallback">授权成功后的回调参数</param>
        /// <returns>token</returns>
        /// <exception cref="System.NotImplementedException"></exception>
        protected virtual AuthToken GetAccessToken(AuthCallback authCallback)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// 使用token换取用户信息
        /// </summary>
        /// <param name="authToken">token信息</param>
        /// <returns>用户信息</returns>
        protected virtual AuthUser GetUserInfo(AuthToken authToken)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// 返回授权url，可自行跳转页面
        /// 不建议使用该方式获取授权地址，不带{@code state}的授权地址，容易受到csrf攻击。
        /// 建议使用{@link AuthDefaultRequest#authorize(String)}方法生成授权地址，在回调方法中对{@code state}进行校验
        /// </summary>
        /// <returns>返回授权地址</returns>
        public virtual string Authorize()
        {
            return this.Authorize(null);
        }

        /// <summary>
        /// 返回带{@code state}参数的授权url，授权回调时会带上这个{@code state}
        /// </summary>
        /// <param name="state">验证授权流程的参数，可以防止csrf</param>
        /// <returns>返回授权地址</returns>
        public virtual string Authorize(string state)
        {
            return UrlBuilder.FromBaseUrl(source.Authorize())
                .QueryParam("response_type", "code")
                .QueryParam("client_id", config.ClientId)
                .QueryParam("redirect_uri", config.RedirectUri)
                .QueryParam("state", GetRealState(state))
                .Build();
        }

        /// <summary>
        /// 返回获取AccessToken的url
        /// </summary>
        /// <param name="code">授权码</param>
        /// <returns>返回获取AccessToken的url</returns>
        protected virtual string AccessTokenUrl(string code)
        {
            return UrlBuilder.FromBaseUrl(source.AccessToken())
                .QueryParam("code", code)
                .QueryParam("client_id", config.ClientId)
                .QueryParam("client_secret", config.ClientSecret)
                .QueryParam("grant_type", "authorization_code")
                .QueryParam("redirect_uri", config.RedirectUri)
                .Build();
        }

        /// <summary>
        /// 返回获取AccessToken的url
        /// </summary>
        /// <param name="refreshToken">refreshToken</param>
        /// <returns>返回获取AccessToken的url</returns>
        protected virtual string RefreshTokenUrl(string refreshToken)
        {
            return UrlBuilder.FromBaseUrl(source.Refresh())
                .QueryParam("client_id", config.ClientId)
                .QueryParam("client_secret", config.ClientSecret)
                .QueryParam("refresh_token", refreshToken)
                .QueryParam("grant_type", "refresh_token")
                .QueryParam("redirect_uri", config.RedirectUri)
                .Build();
        }

        /// <summary>
        /// 返回获取userInfo的url
        /// </summary>
        /// <param name="authToken">token</param>
        /// <returns>返回获取userInfo的url</returns>
        protected virtual string UserInfoUrl(AuthToken authToken)
        {
            return UrlBuilder.FromBaseUrl(source.UserInfo()).QueryParam("access_token", authToken.AccessToken).Build();
        }
        public virtual AuthResponse Login(AuthCallback authCallback)
        {
            try
            {
                AuthChecker.checkCode(source, authCallback);
                AuthChecker.checkState(authCallback.State, source, authStateCache);

                AuthToken authToken = this.GetAccessToken(authCallback);
                AuthUser user = this.GetUserInfo(authToken);
                return new AuthResponse(Convert.ToInt32(AuthResponseStatus.SUCCESS), null, user);
            }
            catch (Exception e)
            {
                return this.ResponseError(e);
            }
        }

        /// <summary>
        /// 返回获取revoke authorization的url
        /// </summary>
        /// <param name="authToken">token</param>
        /// <returns>返回获取revoke authorization的url</returns>
        protected virtual string RevokeUrl(AuthToken authToken)
        {
            return UrlBuilder.FromBaseUrl(source.Revoke()).QueryParam("access_token", authToken.AccessToken).Build();
        }

        /// <summary>
        /// 获取state，如果为空， 则默认取当前日期的时间戳
        /// </summary>
        /// <param name="state">原始的state</param>
        /// <returns>返回不为null的state</returns>
        protected virtual string GetRealState(string state)
        {
            if (string.IsNullOrWhiteSpace(state))
            {
                state = Guid.NewGuid().ToString();
            }
            // 缓存state
            authStateCache.Cache(state, state);
            return state;
        }

        /// <summary>
        /// 处理{@link AuthDefaultRequest#login(AuthCallback)} 发生异常的情况，统一响应参数
        /// </summary>
        /// <param name="e">具体的异常</param>
        /// <returns></returns>
        private AuthResponse ResponseError(Exception e)
        {
            int errorCode = Convert.ToInt32(AuthResponseStatus.FAILURE);
            string errorMsg = e.Message;
            return new AuthResponse(errorCode, errorMsg);
        }

        /// <summary>
        /// 通用的 authorizationCode 协议
        /// </summary>
        /// <param name="code">code码</param>
        /// <returns>HttpResponse</returns>
        protected virtual string DoPostAuthorizationCode(string code)
        {
            return HttpUtils.RequestPost(AccessTokenUrl(code));
        }

        /// <summary>
        /// 通用的 authorizationCode 协议
        /// </summary>
        /// <param name="code">code码</param>
        /// <returns>HttpResponse</returns>
        protected virtual string DoGetAuthorizationCode(string code)
        {
            return HttpUtils.RequestGet(AccessTokenUrl(code));
        }

        /// <summary>
        /// 通用的 用户信息
        /// </summary>
        /// <param name="authToken">token封装</param>
        /// <returns>HttpResponse</returns>
        protected virtual string DoPostUserInfo(AuthToken authToken)
        {
            return HttpUtils.RequestPost(UserInfoUrl(authToken));
        }

        /// <summary>
        /// 通用的 用户信息
        /// </summary>
        /// <param name="authToken">token封装</param>
        /// <returns>HttpResponse</returns>
        protected virtual string DoGetUserInfo(AuthToken authToken)
        {
            return HttpUtils.RequestGet(UserInfoUrl(authToken));
        }

        /// <summary>
        /// 通用的post形式的取消授权方法
        /// </summary>
        /// <param name="authToken">token封装</param>
        /// <returns>HttpResponse</returns>
        protected virtual string DoPostRevoke(AuthToken authToken)
        {
            return HttpUtils.RequestPost(RevokeUrl(authToken));
        }

        /// <summary>
        /// 通用的post形式的取消授权方法
        /// </summary>
        /// <param name="authToken">token封装</param>
        /// <returns>HttpResponse</returns>
        protected virtual string DoGetRevoke(AuthToken authToken)
        {
            return HttpUtils.RequestGet(RevokeUrl(authToken));
        }

    }
}
