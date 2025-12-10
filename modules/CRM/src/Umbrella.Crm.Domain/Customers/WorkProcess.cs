/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：工作流程
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200610
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：WorkProcess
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
    /// WorkProcess:工作流程.
    /// </summary>
    [Serializable]
    [Table("C_M_WorkProcess")]
    public class WorkProcess : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public WorkProcess()
        {
        }
        [JsonConstructor]
        public WorkProcess(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 流程类型
        /// </summary>
        public int ProcessType { get; set; }

        /// <summary>
        /// 模板ID
        /// </summary>
        public Guid? TemplateId { get; set; }

        /// <summary>
        /// 流程标题
        /// </summary>
        [StringLength(254)]
        public string ProcessTitle { get; set; } = string.Empty;

        /// <summary>
        /// 内容，描述
        /// </summary>
        [StringLength(500)]
        public string Describe { get; set; } = string.Empty;

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 抵用开始时间
        /// </summary>
        public DateTime OffsetStartTime { get; set; }

        /// <summary>
        /// 抵用结束时间
        /// </summary>
        public DateTime OffsetEndTime { get; set; }

        /// <summary>
        /// 紧急程度
        /// </summary>
        public int Urgency { get; set; }

        /// <summary>
        /// 审核人
        /// </summary>
        public Guid? Reviewer { get; set; }

        /// <summary>
        /// 抄送人列表
        /// </summary>
        [StringLength(4000)]
        public string CCList { get; set; }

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
