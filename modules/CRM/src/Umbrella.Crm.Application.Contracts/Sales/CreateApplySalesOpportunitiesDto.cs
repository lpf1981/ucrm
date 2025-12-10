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
* │　类    名：CreateApplySalesOpportunitiesDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 销售机会申请的实体映射
    /// </summary>
    public class CreateApplySalesOpportunitiesDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 申请的理由
        /// </summary>
        public string ApplyReason { get; set; } = string.Empty;

        /// <summary>
        /// 申请人ID
        /// </summary>
        public Guid ApplyerID { get; set; }

        /// <summary>
        /// 申请机会对应的ID
        /// </summary>
        public Guid OpportunitiesId { get; set; }

    }
}
