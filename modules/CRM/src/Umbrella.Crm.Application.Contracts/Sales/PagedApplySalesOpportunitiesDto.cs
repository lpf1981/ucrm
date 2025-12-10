/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：申请人的分页实体映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200424
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Sales
* │　类    名：PagedApplySalesOpportunitiesDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 申请人的分页实体映射
    /// </summary>
    public class PagedApplySalesOpportunitiesDto : PagedResultRequestDto
    {
        /// <summary>
        /// 机会ID
        /// </summary>
        public Guid OpportunityId { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int? State { get; set; }
    }
}
