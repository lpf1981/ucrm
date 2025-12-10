using System;

namespace Umbrella.Crm.Customers
{
    public class ContactTransferDto
    {
        /// <summary>
        /// 联系人编号
        /// </summary>
        public Guid ContactId { get; set; }

        /// <summary>
        /// 新负责人的用户编号
        /// </summary>
        public Guid NewOwnerUserId { get; set; }

        /// <summary>
        /// 老负责人加入团队后的权限级别。如果 null 说明移除
        /// </summary>
        public int OldOwnerPermissionLevel { get; set; }
    }
}
