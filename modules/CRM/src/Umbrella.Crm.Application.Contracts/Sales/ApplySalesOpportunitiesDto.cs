/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：销售机会申请的实体映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200422
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Sales
* │　类    名：ApplySalesOpportunitiesDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 销售机会申请的实体映射
    /// </summary>
    public class ApplySalesOpportunitiesDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 审核回复
        /// </summary>
        public string AuditReason { get; set; } = string.Empty;

        /// <summary>
        /// 审核时间
        /// </summary>
        public DateTime? AuditTime { get; set; }

        /// <summary>
        /// 审核人ID
        /// </summary>
        public Guid AuditerId { get; set; }

        /// <summary>
        /// 申请人
        /// </summary>
        public string Applyer { get; set; } = string.Empty;

        /// <summary>
        /// 状态
        /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 申请的理由
        /// </summary>
        public string ApplyReason { get; set; } = string.Empty;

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
        public string ProcessResult { get; set; } = string.Empty;

        /// <summary>
        /// 跟进时间
        /// </summary>
        public DateTime? ProcessingTime { get; set; }

        /// <summary>
        /// 跟进ID
        /// </summary>
        public long ProcessingId { get; set; }
    }
}
