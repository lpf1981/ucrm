using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// ContactBusiness:联系人与商机的关联.
    /// </summary>
    [Serializable]
    [Table("C_M_ContactBusiness")]
    public class ContactBusiness : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public ContactBusiness()
        {
        }
        [JsonConstructor]
        public ContactBusiness(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 联系人编号
        /// </summary>
        public Guid ContactId { get; set; }
        /// <summary>
        /// 商机编号
        /// </summary>
        public Guid BusinessId{ get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
