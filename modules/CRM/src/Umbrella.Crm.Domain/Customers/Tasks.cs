/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：工作任务
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200413
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：Tasks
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
    /// Tasks:工作任务实体类.
    /// </summary>
    [Serializable]
    [Table("C_M_Tasks")]
    public class Tasks : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Tasks()
        {
        }
        [JsonConstructor]
        public Tasks(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 检查
        /// </summary>
        [StringLength(50)]
        public string Check { get; set; } = string.Empty;

        /// <summary>
        /// 任务名
        /// </summary>
        [StringLength(100)]
        public string TaskName { get; set; } = string.Empty;

        /// <summary>
        /// 内容
        /// </summary>
        [StringLength(500)]
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 是否确认接收
        /// </summary>
        public bool IsReceived { get; set; }

        /// <summary>
        /// 接收人
        /// </summary>
        [StringLength(100)]
        public string Receiver { get; set; } = string.Empty;

        /// <summary>
        /// 接收人ID
        /// </summary>
        [StringLength(100)]
        public string ReceiverId { get; set; } = string.Empty;

        /// <summary>
        /// 回复信息
        /// </summary>
        [StringLength(200)]
        public string Respond { get; set; } = string.Empty;

        /// <summary>
        /// 任务发起人
        /// </summary>
        [StringLength(100)]
        public string Sender { get; set; } = string.Empty;

        /// <summary>
        /// 任务发起人ID
        /// </summary>
        public Guid SenderId { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
