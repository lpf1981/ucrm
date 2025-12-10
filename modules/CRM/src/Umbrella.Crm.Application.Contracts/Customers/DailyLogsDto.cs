/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：工作报告的实体映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200415
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：DailyLogsDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// DailyLogsDto:工作报告.
    /// </summary>
    public class DailyLogsDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string DailyTitle { get; set; }
        /// <summary>
        /// 添加人
        /// </summary>
        public string Customer { get; set; } = string.Empty;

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
        /// 回应
        /// </summary>
        public string Respond { get; set; } = string.Empty;

        /// <summary>
        /// 得分
        /// </summary>
        [Range(0,100)]
        public int Score { get; set; } = 60;

        /// <summary>
        /// 接收人id
        /// </summary>
        public Guid? ReceiverId { get; set; }

        /// <summary>
        /// 接收人信息名
        /// </summary>
        public string ReceiverName { get; set; } = string.Empty;

        /// <summary>
        /// 回应的时间
        /// </summary>
        public DateTime? RespondTime { get; set; }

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

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
