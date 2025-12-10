using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Directories
{
    /// <summary>
    /// 用户和地址映射表
    /// </summary>
    [Serializable]
    [Table("U_UserAddressMapping")]
    public class UserAddressMapping : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public UserAddressMapping()
        {
        }
        [JsonConstructor]
        public UserAddressMapping(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 关联的用户ID
        /// </summary>
        public Guid CustomerId { get; set; }

        /// <summary>
        /// 关联的地址信息ID
        /// </summary>
        public Guid AddressId { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
