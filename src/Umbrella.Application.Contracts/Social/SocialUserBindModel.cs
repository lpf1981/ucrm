using System;

namespace Umbrella.Social
{
    public class SocialUserBindModel
    {
        /// <summary>
        /// 用户编号
        /// </summary>
        public Guid UserId { get; set; }
        /// <summary>
        /// 用户类型
        /// </summary>
        public int UserType { get; set; }

        /// <summary>
        /// 社交平台的类型
        /// </summary>
        public int SocialType { get; set; }
        /// <summary>
        /// 授权码
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public string State { get; set; }
    }
}
