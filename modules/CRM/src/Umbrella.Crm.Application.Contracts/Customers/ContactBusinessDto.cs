using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 联系人和商机的关联
    /// </summary>
    public class ContactBusinessDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 联系人编号
        /// </summary>
        public Guid ContactId { get; set; }
        /// <summary>
        /// 商机编号
        /// </summary>
        public Guid BusinessId { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
