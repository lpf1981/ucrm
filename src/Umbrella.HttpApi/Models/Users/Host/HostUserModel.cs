using System;

namespace Umbrella.Models.Users.Host
{
    public class HostUserModel
    {
        /// <summary>
        /// 用户编号
        /// </summary>
        public Guid Id { get; set; }

        public string UserName { get; set; }

        /// <summary>
        /// 用户昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 租户名
        /// </summary>
        public string TenantName { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 部门名
        /// </summary>
        public string deptName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreationTime { get; set; }
    }
}
