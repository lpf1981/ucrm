using System;
using System.ComponentModel.DataAnnotations.Schema;
using Volo.Abp.Domain.Entities.Auditing;

namespace Umbrella.Systems
{
    /// <summary>
    /// 部门表
    /// </summary>
    [Serializable]
    [Table("U_Department")]
    public class Department : FullAuditedAggregateRoot<Guid>
    {
        /// <summary>
        /// 部门名称
        /// </summary>
        public string DepartmentName { get; set; }

        /// <summary>
        /// 父部门 ID
        /// </summary>
        public Guid? ParentId{ get; set; }

        /// <summary>
        /// 显示顺序
        /// </summary>
        public int SortIndex { get; set; }

        /// <summary>
        /// 负责人的用户编号
        /// </summary>
        public Guid LeaderUserId { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 状态,见 CommonStatusTypes 枚举
        /// </summary>
        public int Status { get; set; }
    }
}
