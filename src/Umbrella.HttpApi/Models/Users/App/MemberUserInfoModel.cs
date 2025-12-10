using System;

namespace Umbrella.Models.Users.App
{
    public class MemberUserInfoModel
    {
        /// <summary>
        /// 用户编号
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 用户昵称
        /// </summary>
        public string Nickname { get; set; }

        /// <summary>
        /// 用户头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户性别
        /// </summary>
        public int Sex { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public int Point { get; set; }

        /// <summary>
        /// 经验值
        /// </summary>
        public int Experience { get; set; }

        /// <summary>
        /// 用户等级
        /// </summary>
        public UserLevel Level { get; set; }

    public bool BrokerageEnabled { get; set; }

    public class UserLevel
        {

            /// <summary>
            /// 等级编号
            /// </summary>
            public Guid Id { get; set; }

            /// <summary>
            /// 等级名称
            /// </summary>
            public string Name { get; set; }

            /// <summary>
            /// 等级
            /// </summary>
            public int Level { get; set; }

            /// <summary>
            /// 等级图标
            /// </summary>
            public string Icon { get; set; }

        }
    }
}
