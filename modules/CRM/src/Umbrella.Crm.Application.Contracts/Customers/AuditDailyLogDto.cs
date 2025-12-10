/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：审核工作报告的实体映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200415
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：AuditDailyLogDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// AuditDailyLogDto:工作报告.
    /// </summary>
    public class AuditDailyLogDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 工作记录ID
        /// </summary>
        public Guid DailyLogsId { get; set; }

        /// <summary>
        /// 接收人ID
        /// </summary>
        public Guid? ReceiverId { get; set; }

        /// <summary>
        /// 回应
        /// </summary>
        public string Respond { get; set; } = string.Empty;

        /// <summary>
        /// 类型 0，接收人回复  1，抄送人回复
        /// </summary>
        public int LogType { get; set; }

        /// <summary>
        /// 得分
        /// </summary>
        [Range(0, 100)]
        public int Score { get; set; } = 60;

        /// <summary>
        /// 回应的时间
        /// </summary>
        public DateTime? RespondTime { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
