using System;
using System.Collections.Generic;
using System.Text;

namespace Umbrella.Users
{
    public class LoginRequest
    {
        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 登录的第三方凭证
        /// </summary>
        public string SessionAuthId { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string Nickname { get; set; }

        /// <summary>
        /// 用户性别
        /// </summary>
        public int? Gender { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 编码
        /// </summary>
        public int Invitecode { get; set; }
    }
}
