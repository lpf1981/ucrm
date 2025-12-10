/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：销售机会的分页实体
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200331
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Sales
* │　类    名：PagedSalesOpportunitiesDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 销售机会的分页实体
    /// </summary>
    public class PagedSalesOpportunitiesDto : PagedResultRequestDto
    {
        /// <summary>
        /// 用户名/联系人名/销售编号
        /// </summary>
        public string Keyword { get; set; } = string.Empty;

        /// <summary>
        /// 等级
        /// </summary>
        public int? Grade { get; set; }

        /// <summary>
        /// 阶段
        /// </summary>
        public int? Stage { get; set; }

        /// <summary>
        /// 机会来源
        /// </summary>
        public int? SaleSource { get; set; }

        /// <summary>
        /// 指派人ID
        /// </summary>
        public Guid? AssignorId { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int? State { get; set; }
    }
}
