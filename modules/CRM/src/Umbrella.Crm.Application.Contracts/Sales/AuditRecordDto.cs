/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：审核记录的实体映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200422
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Sales
* │　类    名：AssignSalesOpportunitiesDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 审核记录的实体映射
    /// </summary>
    public class AuditRecordDto : FullAuditedEntityDto<Guid>
    {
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
        public string AuditReason { get; set; } = string.Empty;

        /// <summary>
        /// 附件的路径
        /// </summary>
        public string Attachments { get; set; } = string.Empty;
    }
}
