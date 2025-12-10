/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：任务提醒
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200420
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：TaskReminder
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
    /// TaskReminder:任务提醒实体类.
    /// </summary>
    [Serializable]
    [Table("C_M_TaskReminder")]
    public class TaskReminder : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public TaskReminder()
        {
        }
        [JsonConstructor]
        public TaskReminder(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 附件
        /// </summary>
        [StringLength(200)]
        public string Attachments { get; set; } = string.Empty;

        /// <summary>
        /// 详情
        /// </summary>
        [StringLength(500)]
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
        [StringLength(50)]
        public string Viewer { get; set; } = string.Empty;

        /// <summary>
        /// 状态
        /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        [StringLength(200)]
        public string TaskTitle { get; set; } = string.Empty;

        /// <summary>
        /// 业务类型
        /// </summary>
        public int BusinessType { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
