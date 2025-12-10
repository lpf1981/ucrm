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
    public class LinkedInAuthRequest : DefaultAuthRequest
    {
        public LinkedInAuthRequest(ClientConfig config) : base(config, new LinkedInAuthSource())
        {
        }

        public LinkedInAuthRequest(ClientConfig config, IAuthStateCache authStateCache)
            : base(config, new LinkedInAuthSource(), authStateCache)
        {
        }

        protected override AuthToken GetAccessToken(AuthCallback authCallback)
        {
            return this.getToken(AccessTokenUrl(authCallback.Code));
        }

        protected override AuthUser GetUserInfo(AuthToken authToken)
        {
            var AccessToken = authToken.AccessToken;
            var reqParams = new Dictionary<string, object>
            {
                { "Host", "api.linkedin.com" },
                { "Connection", "Keep-Alive" },
                { "Authorization", "Bearer " + AccessToken }
            };
            var response = HttpUtils.RequestGet(UserInfoUrl(authToken), reqParams);

            var userObj = response.ParseObject();

            this.CheckResponse(userObj);

            string userName = GetUserName(userObj);

            // 获取用户头像
            string avatar = this.GetAvatar(userObj);

            // 获取用户邮箱地址
            string email = this.GetUserEmail(AccessToken);


            var authUser = new AuthUser
            {
                Uuid = userObj.GetString("id"),
                Username = userName,
                Nickname = userName,
                Avatar = avatar,
                Email = email,
                Gender = AuthUserGender.UNKNOWN,
                Token = authToken,
                Source = source.GetName(),
                OriginalUser = userObj,
                OriginalUserStr = response
            };
            return authUser;
        }

        /// <summary>
        /// 获取用户的真实名
        /// </summary>
        /// <param name="userInfoObject">用户json对象</param>
        /// <returns>用户名</returns>
        private string GetUserName(Dictionary<string, object> userInfoObject)
        {
            string firstName, lastName;
            // 获取firstName
            if (userInfoObject.ContainsKey("localizedFirstName"))
            {
                firstName = userInfoObject.GetString("localizedFirstName");
            }
            else
            {
                firstName = GetUserName(userInfoObject, "firstName");
            }
            // 获取lastName
            if (userInfoObject.ContainsKey("localizedLastName"))
            {
                lastName = userInfoObject.GetString("localizedLastName");
            }
            else
            {
                lastName = GetUserName(userInfoObject, "lastName");
            }
            return firstName + " " + lastName;
        }

        /// <summary>
        /// 获取用户的头像
        /// </summary>
        /// <param name="userInfoObject">用户json对象</param>
        /// <returns>用户的头像地址</returns>
        private string GetAvatar(Dictionary<string, object> userInfoObject)
        {
            string avatar = null;
            var profilePictureObject = userInfoObject.GetJSONObject("profilePicture");
            if (profilePictureObject.ContainsKey("displayImage~"))
            {
                var displayImageElements = profilePictureObject.GetJSONObject("displayImage~")
                    .GetJSONArray("elements");
                if (null != displayImageElements && displayImageElements.Count > 0)
                {
                    var largestImageObj = displayImageElements[displayImageElements.Count - 1];
                    avatar = largestImageObj.GetJSONArray("identifiers")[0].GetString("identifier");
                }
            }
            return avatar;
        }

        /// <summary>
        /// 获取用户的email
        /// </summary>
        /// <param name="AccessToken">用户授权后返回的token</param>
        /// <returns>用户的邮箱地址</returns>
        private string GetUserEmail(string AccessToken)
        {
            string email = null;
            var reqParams = new Dictionary<string, object>();
            reqParams.Add("Host", "api.linkedin.com");
            reqParams.Add("Connection", "Keep-Alive");
            reqParams.Add("Authorization", "Bearer " + AccessToken);
            var emailResponse = HttpUtils.RequestGet("https://api.linkedin.com/v2/emailAddress?q=members&projection=(elements*(handle~))", reqParams);

            var emailObj = emailResponse.ParseObject();
            this.CheckResponse(emailObj);
            var listObject = emailObj.GetJSONArray("elements");
            if (listObject != null && listObject.Count > 0)
            {
                email = listObject[listObject.Count - 1].GetJSONObject("handle~").GetString("emailAddress");
            }

            return email;
        }

        private string GetUserName(Dictionary<string, object> userInfoObject, string nameKey)
        {
            string firstName;
            var firstNameObj = userInfoObject.GetJSONObject(nameKey);
            var localizedObj = firstNameObj.GetJSONObject("localized");
            var preferredLocaleObj = firstNameObj.GetJSONObject("preferredLocale");
            firstName = localizedObj.GetString(preferredLocaleObj.GetString("language") + "_" + preferredLocaleObj.GetString("country"));
            return firstName;
        }

        public override AuthResponse Refresh(AuthToken oldToken)
        {
            string refreshToken = oldToken.refreshToken;
            if (refreshToken.IsNullOrWhiteSpace())
            {
                throw new Exception(AuthResponseStatus.REQUIRED_REFRESH_TOKEN.GetDesc());
            }
            string RefreshTokenUrl = this.RefreshTokenUrl(refreshToken);

            return new AuthResponse(AuthResponseStatus.SUCCESS.GetCode(), AuthResponseStatus.SUCCESS.GetDesc(), this.getToken(RefreshTokenUrl));
        }

        /// <summary>
        /// 获取token，适用于获取access_token和刷新token
        /// </summary>
        /// <param name="AccessTokenUrl">实际请求token的地址</param>
        /// <returns>token对象</returns>
        private AuthToken getToken(string AccessTokenUrl)
        {
            var reqParams = new Dictionary<string, object>();
            reqParams.Add("Host", "www.linkedin.com");
            reqParams.Add("Content-Type", "application/x-www-form-urlencoded");

            string response = HttpUtils.RequestPost(AccessTokenUrl, null, reqParams);
            string AccessTokenStr = response;
            var AccessTokenObject = AccessTokenStr.ParseObject();

            this.CheckResponse(AccessTokenObject);

            var authToken = new AuthToken();
            authToken.AccessToken = AccessTokenObject.GetString("access_token");
            authToken.refreshToken = AccessTokenObject.GetString("refresh_token");
            authToken.expireIn = AccessTokenObject.GetInt32("expire_in");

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
                .QueryParam("response_type", "code")
                .QueryParam("client_id", config.ClientId)
                .QueryParam("redirect_uri", config.RedirectUri)
                .QueryParam("scope", config.Scope.IsNullOrWhiteSpace() ? "r_liteprofile%20r_emailaddress%20w_member_social" : config.Scope)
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
                .QueryParam("projection", "(id,firstName,lastName,profilePicture(displayImage~:playableStreams))")
                .Build();
        }

        /// <summary>
        /// 校验请求结果
        /// </summary>
        /// <param name="dic">请求结果</param>
        /// <exception cref="Exception">如果请求结果正常，则返回Exception</exception>
        private void CheckResponse(Dictionary<string, object> dic)
        {
            if (dic.ContainsKey("error"))
            {
                throw new Exception($"{dic.GetString("error_description")}");
            }
        }
    }
}