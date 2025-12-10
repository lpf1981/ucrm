using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 联系人与商机的关联
    /// </summary>
    public class CreateContactBusinessDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 联系人编号
        /// </summary>
        public Guid ContactId { get; set; }
        /// <summary>
        /// 商机编号
        /// </summary>
        public Guid BusinessId { get; set; }
    }
}
