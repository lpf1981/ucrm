/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：创建工作报告的实体映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200415
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：CreateDailylogDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 创建工作报告的实体映射
    /// </summary>
    public class CreateTaskReminderDto : CreationAuditedEntityDto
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
        /// 接收人
        /// </summary>
        public Guid? ReceiverId { get; set; }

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
    }
}
