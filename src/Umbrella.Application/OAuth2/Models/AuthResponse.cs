using System;
using Umbrella.OAuth2.Enums;

namespace Umbrella.OAuth2.Models
{
    public class AuthResponse
    {
        /// <summary>
        /// 授权响应状态码
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 授权响应信息
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 授权响应数据，当且仅当 code = 2000 时返回
        /// </summary>
        public object Data { get; set; }

        /// <summary>
        /// 是否请求成功
        /// </summary>
        /// <returns>return true or false</returns>
        public bool Ok()
        {
            return this.Code == Convert.ToInt32(AuthResponseStatus.SUCCESS);
        }

        public AuthResponse(int code, string msg, object data = null)
        {
            this.Code = code;
            this.Msg = msg;
            this.Data = data;
        }
    }
}