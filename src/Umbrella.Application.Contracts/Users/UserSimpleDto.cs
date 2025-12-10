using System;

namespace Umbrella.Users
{
    public class UserSimpleDto
    {
        /// <summary>
        /// 用户编号
        /// </summary>
        public Guid Id { get; set; }

        public string Username { get; set; }

        /// <summary>
        /// 用户昵称
        /// </summary>
        public string Nickname;

        /// <summary>
        /// 部门ID
        /// </summary>
        public Guid DeptId { get; set; }

        /// <summary>
        /// Guid
        /// </summary>
        public string DeptName { get; set; }
    }
}
