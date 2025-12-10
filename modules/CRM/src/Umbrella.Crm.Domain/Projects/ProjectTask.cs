/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：项目的关联任务
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20221014
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Projects
* │　类    名：ProjectTask
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Projects
{
    /// <summary>
    /// ProjectItems:项目的关联任务.
    /// </summary>
    [Serializable]
    [Table("C_M_ProjectTask")]
    public class ProjectTask : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public ProjectTask()
        {
        }
        [JsonConstructor]
        public ProjectTask(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 项目ID
        /// </summary>
        public Guid ProjectId { get; set; }

        /// <summary>
        /// 任务名
        /// </summary>
        [StringLength(254)]
        public string ProjectTaskName { get; set; }

        /// <summary>
        /// 任务接收人
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// 任务接收时间
        /// </summary>
        public DateTime? AcceptanceTime { get; set; }

        /// <summary>
        /// 实际结束时间
        /// </summary>
        public DateTime? ActualEndTime { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
