/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：每日工作记录的实体类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200331
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：DailyLogs
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// DailyLogs:工作记录实体类.
    /// </summary>
    [Serializable]
    [Table("C_M_DailyLogs")]
    public class DailyLogs : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public DailyLogs()
        {
        }
        [JsonConstructor]
        public DailyLogs(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 关联的任务ID
        /// </summary>
        public Guid? WorkPlanId { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string DailyTitle { get; set; }

        /// <summary>
        /// 附件
        /// </summary>
        [StringLength(200)]
        public string Attachments { get; set; } = string.Empty;

        /// <summary>
        /// 附件类型
        /// </summary>
        [StringLength(20)]
        public string AttachmentsTypes { get; set; } = string.Empty;

        /// <summary>
        /// 日志描述
        /// </summary>
        [StringLength(500)]
        public string Remarks { get; set; } = string.Empty;

        /// <summary>
        /// 接收人
        /// </summary>
        public Guid? ReceiverId { get; set; }

        /// <summary>
        /// 回应的时间
        /// </summary>
        public DateTime? LastRespondTime { get; set; }

        /// <summary>
        /// 最后一次回应的内容
        /// </summary>
        [StringLength(500)]
        public string LastRespond { get; set; } = string.Empty;

        /// <summary>
        /// 最后一次回应人的ID
        /// </summary>
        public Guid LastResponderId { get; set; }

        /// <summary>
        /// 得分
        /// </summary>
        [Range(0, 100)]
        public float Score { get; set; } = 60;

        /// <summary>
        /// 抄送人
        /// </summary>
        [StringLength(500)]
        public string CCList { get; set; } = string.Empty;

        /// <summary>
        /// 类型
        /// </summary>
        [StringLength(20)]
        public string DailyType { get; set; } = string.Empty;

        /// <summary>
        /// 是否可见
        /// </summary>
        public bool IsVisible { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

        [NotMapped]
        public bool IsAudit { get; set; }

        /// <summary>
        /// 审核记录
        /// </summary>
        public List<AuditDailyLog> AuditDailylogs { get; set; }
    }
}
