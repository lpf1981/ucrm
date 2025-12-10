/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：销售机会申请的实体类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200420
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Sales
* │　类    名：ApplySalesOpportunities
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
    /// AssignSalesOpportunities：销售机会申请的实体类.
    /// </summary>
    [Serializable]
    [Table("C_M_ApplySalesOpportunities")]
    public class ApplySalesOpportunities : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public ApplySalesOpportunities()
        {
        }
        [JsonConstructor]
        public ApplySalesOpportunities(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 审核回复
        /// </summary>
        [StringLength(500)]
        public string AuditReason { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        public DateTime? AuditTime { get; set; }

        /// <summary>
        /// 审核人ID
        /// </summary>
        public Guid AuditerId { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 申请的理由
        /// </summary>
        [StringLength(500)]
        public string ApplyReason { get; set; }

        /// <summary>
        /// 申请/分配时间
        /// </summary>
        public DateTime ApplyTime { get; set; }

        /// <summary>
        /// 申请人ID
        /// </summary>
        public Guid ApplyerID { get; set; }

        /// <summary>
        /// 申请机会对应的ID
        /// </summary>
        public Guid OpportunitiesId { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [StringLength(500)]
        public string ProcessResult { get; set; }

        /// <summary>
        /// 跟进时间
        /// </summary>
        public DateTime? ProcessingTime { get; set; }

        /// <summary>
        /// 跟进ID
        /// </summary>
        public Guid ProcessingId { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
