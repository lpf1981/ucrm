/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：审核记录
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200515
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Sales
* │　类    名：AuditRecord
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// AuditRecord:审核记录.
    /// </summary>
    [Serializable]
    [Table("C_M_AuditRecord")]
    public class AuditRecord : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public AuditRecord()
        {
        }
        [JsonConstructor]
        public AuditRecord(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 记录类型
        /// </summary>
        public int RecordType { get; set; }

        /// <summary>
        /// 记录ID
        /// </summary>
        public Guid RecordId { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 意见
        /// </summary>
        [StringLength(500)]
        public string AuditReason { get; set; }

        /// <summary>
        /// 附件的路径
        /// </summary>
        [StringLength(254)]
        public string Attachments { get; set; }
    }
}
