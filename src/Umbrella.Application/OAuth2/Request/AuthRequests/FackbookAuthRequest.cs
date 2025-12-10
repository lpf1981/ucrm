using System;
using System.Collections.Generic;
using Umbrella.OAuth2.Cache;
using Umbrella.OAuth2.Config;
using Umbrella.OAuth2.Enums;
using Umbrella.OAuth2.Models;
using Umbrella.OAuth2.Utils;
using Umbrella.Enums;

namespace Umbrella.OAuth2.Request
{
    public class FackbookAuthRequest : DefaultAuthRequest
    {
        public FackbookAuthRequest(ClientConfig config) : base(config, new FackbookAuthSource())
        {
        }

        public FackbookAuthRequest(ClientConfig config, IAuthStateCache authStateCache)
            : base(config, new FackbookAuthSource(), authStateCache)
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
                expireIn = AccessTokenObject.GetInt32("expires_in"),
                tokenType = AccessTokenObject.GetString("token_type"),
                code = authCallback.Code
            };
            return authToken;
        }

        protected override AuthUser GetUserInfo(AuthToken authToken)
        {
            var response = DoGetUserInfo(authToken);
            var userObj = response.ParseObject();
            this.CheckResponse(userObj);

            var authUser = new AuthUser
            {
                Uuid = userObj.GetString("id"),
                Username = userObj.GetString("name"),
                Nickname = userObj.GetString("name"),
                Avatar = GetUserPicture(userObj),
                Location = userObj.GetString("locale"),
                Email = userObj.GetString("email"),
                Gender = GlobalAuthUtil.GetRealGender(userObj.GetString("gender")),
                Token = authToken,
                Source = source.GetName(),
                OriginalUser = userObj,
                OriginalUserStr = response
            };
            return authUser;
        }

        private string GetUserPicture(Dictionary<string, object> userObj)
        {
            string picture = null;
            if (userObj.ContainsKey("picture"))
            {
                var pictureObj = userObj.GetString("picture").ParseObject();
                pictureObj = pictureObj.GetString("data").ParseObject();
                if (null != pictureObj)
                {
                    picture = pictureObj.GetString("url");
                }
            }
            return picture;
        }

        /// <summary>
        /// 返回获取userInfo的url
        /// </summary>
        /// <param name="authToken">用户token</param>
        /// <returns>返回获取userInfo的url</returns>
        protected override string UserInfoUrl(AuthToken authToken)
        {
            return UrlBuilder.FromBaseUrl(source.UserInfo())
                .QueryParam("access_token", authToken.AccessToken)
                .QueryParam("fields", "id,name,birthday,gender,hometown,email,devices,picture.width(400)")
                .Build();
        }

        /// <summary>
        /// 检查响应内容是否正确
        /// </summary>
        /// <param name="dic">请求响应内容</param>
        /// <exception cref="Exception"></exception>
        private void CheckResponse(Dictionary<string, object> dic)
        {
            if (dic.ContainsKey("error"))
            {
                throw new Exception($"{dic.GetString("error").ParseObject().GetString("message")}");
            }
        }
    }
}