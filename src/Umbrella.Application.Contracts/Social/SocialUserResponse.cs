using System;

namespace Umbrella.Social
{
    public class SocialUserResponse
    {
        /// <summary>
        /// 社交用户
        /// </summary>
        public string Openid { get; set; }

        /// <summary>
        /// 社交用户的昵称
        /// </summary>
        public string Nickname { get; set; }

        /// <summary>
        /// 社交用户的头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        /// 关联的用户编号
        /// </summary>
        public Guid UserId { get; set; }
    }
}
