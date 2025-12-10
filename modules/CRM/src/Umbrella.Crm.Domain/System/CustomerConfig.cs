using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.System
{
    /// <summary>
    /// 客户配置信息
    /// </summary>
    [Serializable]
    [Table("C_M_CustomerConfig")]
    public class CustomerConfig : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public CustomerConfig()
        {
        }
        [JsonConstructor]
        public CustomerConfig(Guid id)
        {
            Id = id;
        }
        public int DataType { get; set; }

        /// <summary>
        /// 规则适用人群
        /// </summary>
        public string? UserIds { get; set; }

        /// <summary>
        /// 规则适用部门
        /// </summary>
        public string? DeptIds { get; set; }

        /// <summary>
        /// 数量上限
        /// </summary>
        public int MaxCount { get; set; }

        /// <summary>
        /// 成交客户是否占有拥有客户数
        /// </summary>
        public bool DealCountEnabled { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
