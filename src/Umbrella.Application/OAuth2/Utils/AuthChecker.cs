using System;
using System.Linq;
using Umbrella.OAuth2.Config;
using Umbrella.OAuth2.Enums;
using Umbrella.Enums;
using Umbrella.OAuth2.Models;
using Umbrella.OAuth2.Cache;

namespace Umbrella.OAuth2.Utils
{
    public class AuthChecker
    {
        /// <summary>
        /// 是否支持第三方登录
        /// </summary>
        /// <param name="config"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        public static bool isSupportedAuth(ClientConfig config, IAuthSource source)
        {

            bool isSupported = !string.IsNullOrWhiteSpace(config.ClientId) && !string.IsNullOrWhiteSpace(config.ClientSecret) && !string.IsNullOrWhiteSpace(config.RedirectUri);
            /*if (isSupported && DefaultAuthSource.ALIPAY == source)
            {
                isSupported = StringUtils.isNotEmpty(config.getAlipayPublicKey());
            }
            if (isSupported && AuthDefaultSource.STACK_OVERFLOW == source)
            {
                isSupported = StringUtils.isNotEmpty(config.getStackOverflowKey());
            }
            if (isSupported && AuthDefaultSource.WECHAT_ENTERPRISE == source)
            {
                isSupported = StringUtils.isNotEmpty(config.getAgentId());
            }*/      

            return isSupported;
        }

        /// <summary>
        /// 检查配置合法性。针对部分平台， 对redirect uri有特定要求。一般来说redirect uri都是http://，而对于facebook平台， redirect uri 必须是https的链接
        /// </summary>
        /// <param name="config"></param>
        /// <param name="source"></param>
        /// <exception cref="Exception"></exception>
        public static void CheckConfig(ClientConfig config, IAuthSource source)
        {
            string redirectUri = config.RedirectUri;
            if (!GlobalAuthUtil.IsHttpProtocol(redirectUri) && !GlobalAuthUtil.IsHttpsProtocol(redirectUri))
            {
                throw new Exception(AuthResponseStatus.ILLEGAL_REDIRECT_URI.GetDesc());
            }
            // facebook的回调地址必须为https的链接
            if ("FACEBOOK".Equals(source.GetName().ToUpper()) && !GlobalAuthUtil.IsHttpsProtocol(redirectUri))
            {
                // Facebook's redirect uri must use the HTTPS protocol
                throw new Exception(AuthResponseStatus.ILLEGAL_REDIRECT_URI.GetDesc());
            }
            // 支付宝在创建回调地址时，不允许使用localhost或者127.0.0.1
            if ("ALIPAY".Equals(source.GetName().ToUpper()) && GlobalAuthUtil.IsLocalHost(redirectUri))
            {
                // The redirect uri of alipay is forbidden to use localhost or 127.0.0.1
                throw new Exception(AuthResponseStatus.ILLEGAL_REDIRECT_URI.GetDesc());
            }
        }

        /// <summary>
        /// 校验回调传回的code
        /// {@code v1.10.0}版本中改为传入{@code source}和{@code callback}，对于不同平台使用不同参数接受code的情况统一做处理
        /// </summary>
        /// <param name="source">当前授权平台</param>
        /// <param name="callback">从第三方授权回调回来时传入的参数集合</param>
        /// <exception cref="Exception"></exception>
        public static void checkCode(IAuthSource source, AuthCallback callback)
        {
            string code = callback.Code;
            if (source.GetName().ToUpper().Equals(DefaultAuthSourceTypes.ALIPAY_MP.ToString()))
            {
                code = callback.Auth_code;
            }
            else if ("HUAWEI".Equals(source.GetName().ToUpper()))
            {
                code = callback.Authorization_code;
            }
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new Exception(AuthResponseStatus.ILLEGAL_CODE.GetDesc());
            }
        }

        /// <summary>
        /// 校验回调传回的{@code state}，为空或者不存在
        /// {@code state}不存在的情况只有两种：
        /// 1. {@code state}已使用，被正常清除
        /// 2. {@code state}为前端伪造，本身就不存在
        /// </summary>
        /// <param name="state">{@code state}一定不为空</param>
        /// <param name="source"></param>
        /// <param name="authStateCache"> {@code authStateCache} state缓存实现</param>
        /// <exception cref="Exception"></exception>
        public static void checkState(string state, IAuthSource source, IAuthStateCache authStateCache)
        {
            if (string.IsNullOrWhiteSpace(state) || !authStateCache.ContainsKey(state))
            {
                throw new Exception(AuthResponseStatus.ILLEGAL_STATUS.GetDesc());
            }
        }
    }
}