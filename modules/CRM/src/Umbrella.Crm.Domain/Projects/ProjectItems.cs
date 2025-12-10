/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：项目的子项目
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20221014
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Projects.Domain
* │　类    名：ProjectItems
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Projects
{
    /// <summary>
    /// ProjectItems:项目的子项目.
    /// </summary>
    [Serializable]
    [Table("C_M_ProjectItems")]
    public class ProjectItems : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public ProjectItems()
        {
        }
        [JsonConstructor]
        public ProjectItems(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 项目
        /// </summary>
        [StringLength(254)]
        [Required]
        public string ItemName { get; set; }

        /// <summary>
        /// 项目类型，对应TaskTypes
        /// </summary>
        public int ItemsType { get; set; }

        /// <summary>
        /// 项目描述
        /// </summary>
        [StringLength(4000)]
        public string ItemDescribe { get; set; }

        /// <summary>
        /// 项目需求描述
        /// </summary>
        [StringLength(4000)]
        public string RequirementsDescribe { get; set; }

        /// <summary>
        /// 验收标准
        /// </summary>
        [StringLength(4000)]
        public string AcceptanceCriteria { get; set; }

        /// <summary>
        /// 关联的文档
        /// </summary>
        public virtual List<ProjectDocument> ProjectDocuments { get; set; }

        /// <summary>
        /// 项目关联任务
        /// </summary>
        public virtual List<ProjectTask> ProjectTasks { get; set; }

        /// <summary>
        /// 项目ID
        /// </summary>
        public Guid ProjectId { get; set; }

        /// <summary>
        /// 父节点ID
        /// </summary>
        public Guid ParentNode { get; set; }

        /// <summary>
        /// 所属项目模块
        /// </summary>
        public Guid ProjectModuleId { get; set; }

        /// <summary>
        /// 预计开始时间
        /// </summary>
        public DateTime? EstimatedStartTime { get; set; }

        /// <summary>
        /// 预计结束时间
        /// </summary>
        public DateTime? EstimatedEndTime { get; set; }

        /// <summary>
        /// 实际开始时间
        /// </summary>
        public DateTime? ActualStartTime { get; set; }

        /// <summary>
        /// 实际结束时间
        /// </summary>
        public DateTime? ActualEndTime { get; set; }

        /// <summary>
        /// 项目预计的工时（小时）
        /// </summary>
        public long EstimatedWorkTime { get; set; }

        /// <summary>
        /// 项目实际的工时
        /// </summary>
        public long ActualWorkTime { get; set; }

        /// <summary>
        /// 任务状态
        /// </summary>
        public int ProjectItemState { get; set; }
    }
}
