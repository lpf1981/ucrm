using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 机会转移记录实体
    /// </summary>
    [Serializable]
    [Table("C_M_OpportunitiesTransferLog")]
    public class OpportunitiesTransferLog : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public OpportunitiesTransferLog()
        {
        }
        [JsonConstructor]
        public OpportunitiesTransferLog(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 转移时间
        /// </summary>
        public DateTime TransferTime { get; set; } 

        /// <summary>
        /// 转移的用户ID
        /// </summary>
        public Guid ToTransferUserId { get; set; }

        /// <summary>
        /// 原用户ID
        /// </summary>
        public Guid FromTransferUserId { get; set; }

        /// <summary>
        /// 原因
        /// </summary>
        public string? Reason { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
