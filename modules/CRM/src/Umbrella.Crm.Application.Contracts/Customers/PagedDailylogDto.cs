/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：工作报告查询参数
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200414
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：PagedDailylogDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 工作报告查询参数
    /// </summary>
    public class PagedDailyLogDto : PagedResultRequestDto
    {
        /// <summary>
        /// 创建人
        /// </summary>
        public Guid? CreaterId { get; set; }

        /// <summary>
        /// 接收人id
        /// </summary>
        public Guid? ReceiverId { get; set; }
    }
}
