/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：每日工作记录的审核的实体类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200331
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：AuditDailyLog
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// AuditDailyLog:工作记录审核实体类.
    /// </summary>
    [Serializable]
    [Table("C_M_AuditDailyLog")]
    public class AuditDailyLog : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public AuditDailyLog()
        {
        }
        [JsonConstructor]
        public AuditDailyLog(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 工作记录ID
        /// </summary>
        public Guid DailyLogsId { get; set;}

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
        public float Score { get; set; } = 60;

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
