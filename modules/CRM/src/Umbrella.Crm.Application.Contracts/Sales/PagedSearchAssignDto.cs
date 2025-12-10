/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：查询销售机会分配的分页实体映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200415
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Sales
* │　类    名：PagedSearchAssignDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 查询销售机会分配的分页实体映射
    /// </summary>
    public class PagedSearchAssignDto : PagedResultRequestDto
    {
        /// <summary>
        /// 分配的机会ID
        /// </summary>
        public Guid AssignorId { get; set; }
    }
}
