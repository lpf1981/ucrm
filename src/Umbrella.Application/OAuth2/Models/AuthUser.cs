using Umbrella.OAuth2.Enums;

namespace Umbrella.OAuth2.Models
{
    public class AuthUser
    {
        /// <summary>
        /// 用户第三方系统的唯一id。在调用方集成改组件时，可以用uuid + source唯一确定一个用户
        /// </summary>
        public string Uuid { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// 用户昵称
        /// </summary>
        public string Nickname { get; set; }

        /// <summary>
        /// 用户头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        /// 用户网址
        /// </summary>
        public string Blog { get; set; }

        /// <summary>
        /// 所在公司
        /// </summary>
        public string Company { get; set; }

        /// <summary>
        /// 位置
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// 用户邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 用户备注（各平台中的用户个人介绍）
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 性别
        /// </summary>
        public AuthUserGender Gender { get; set; }

        /// <summary>
        /// 用户来源
        /// </summary>
        public string Source { get; set; }

        /// <summary>
        /// 用户授权的token信息
        /// </summary>
        public AuthToken Token { get; set; }

        /// <summary>
        /// 原有的用户信息(第三方返回的)
        /// </summary>
        public object OriginalUser { get; set; }

        /// <summary>
        /// 源有用户
        /// </summary>
        public string OriginalUserStr { get; set; }
    }
}