/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：任务提醒实体类的实体映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200522
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：TaskReminderDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// TaskReminderDto:任务提醒实体类的实体映射.
    /// </summary>
    public class TaskReminderDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 附件
        /// </summary>
        public string Attachments { get; set; } = string.Empty;

        /// <summary>
        /// 详情
        /// </summary>
        public string Details { get; set; } = string.Empty;

        /// <summary>
        /// 类型
        /// </summary>
        public int TaskType { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public string TaskTypeName { get; set; } = string.Empty;

        /// <summary>
        /// 接收人ID
        /// </summary>
        public Guid? ReceiverId { get; set; }

        /// <summary>
        /// 接收人
        /// </summary>
        public string Receiver { get; set; } = string.Empty;

        /// <summary>
        /// 关联ID，如果是机会申请，关联的就是机会ID
        /// </summary>
        public Guid? CorrelationId { get; set; }

        /// <summary>
        /// 查看人
        /// </summary>
        public Guid? ViewerId { get; set; }

        /// <summary>
        /// 查看人
        /// </summary>
        public string Viewer { get; set; } = string.Empty;

        /// <summary>
        /// 状态
        /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string TaskTitle { get; set; } = string.Empty;

        /// <summary>
        /// 业务类型
        /// </summary>
        public int BusinessType { get; set; }

        /// <summary>
        /// 业务类型名
        /// </summary>
        public string BusinessTypeName { get; set; } = string.Empty;
    }
}
