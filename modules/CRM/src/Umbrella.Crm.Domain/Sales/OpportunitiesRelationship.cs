using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 机会和用户映射关系
    /// </summary>
    [Serializable]
    [Table("C_M_OpportunitiesRelationship")]
    public class OpportunitiesRelationship : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public OpportunitiesRelationship()
        {
        }
        [JsonConstructor]
        public OpportunitiesRelationship(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 关联的用户
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Crm 类型
        /// </summary>
        public int DataType { get; set; }

        /// <summary>
        /// 数据编号
        /// </summary>
        public Guid DataId { get; set; }

        /// <summary>
        /// 权限级别
        /// </summary>
        public int Level { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
