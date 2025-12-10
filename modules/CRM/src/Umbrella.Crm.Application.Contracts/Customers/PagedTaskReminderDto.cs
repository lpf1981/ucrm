/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：任务提醒实体类的查询参数
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200414
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：PagedTaskReminderDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 任务提醒实体类的查询参数
    /// </summary>
    public class PagedTaskReminderDto : PagedResultRequestDto
    {
        /// <summary>
        /// 关键字
        /// </summary>
        public string Keyword { get; set; } = string.Empty;

        public int TaskType { get; set; }

        public Guid? ReceiverId { get; set; }
        }
}
