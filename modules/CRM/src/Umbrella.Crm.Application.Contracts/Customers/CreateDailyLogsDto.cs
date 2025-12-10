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
    public class CreateDailyLogsDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string DailyTitle { get; set; }

        /// <summary>
        /// 附件
        /// </summary>
        public string Attachments { get; set; } = string.Empty;

        /// <summary>
        /// 附件类型
        /// </summary>
        public string AttachmentsTypes { get; set; } = string.Empty;

        /// <summary>
        /// 日志内容
        /// </summary>
        public string Remarks { get; set; } = string.Empty;

        /// <summary>
        /// 接收人
        /// </summary>
        public Guid? ReceiverId { get; set; }

        /// <summary>
        /// 抄送人
        /// </summary>
        public string CCList { get; set; } = string.Empty;

        /// <summary>
        /// 类型
        /// </summary>
        public string DailyType { get; set; } = string.Empty;

        /// <summary>
        /// 是否可见
        /// </summary>
        public bool IsVisible { get; set; }

        public bool IsAudit { get; set; }

    }
}
