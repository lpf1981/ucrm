/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：项目子项目的映射类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20221026
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Projects
* │　类    名：ProjectDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AutoMapper.Configuration.Annotations;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Projects
{
    /// <summary>
    /// ProjectItemsDto:项目的子项目.
    /// </summary>
    public class ProjectItemsDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 项目
        /// </summary>
        [MaxLength(254)]
        [Required]
        public string ItemName { get; set; } = string.Empty;

        /// <summary>
        /// 项目类型，对应TaskTypes
        /// </summary>
        public int ItemsType { get; set; }

        /// <summary>
        /// 项目描述
        /// </summary>
        [MaxLength(4000)]
        public string ItemDescribe { get; set; } = string.Empty;

        /// <summary>
        /// 项目需求描述
        /// </summary>
        [MaxLength(4000)]
        public string RequirementsDescribe { get; set; } = string.Empty;

        /// <summary>
        /// 验收标准
        /// </summary>
        [MaxLength(4000)]
        public string AcceptanceCriteria { get; set; } = string.Empty;

        /// <summary>
        /// 关联的文档
        /// </summary>
        public virtual List<ProjectDocumentDto>? ProjectDocuments { get; set; }

        /// <summary>
        /// 任务的关联
        /// </summary>
        public List<ProjectTaskDto>? ProjectTasks { get; set; }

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
        /// 模块名
        /// </summary>
        public string ProjectModuleName { get; set; } = string.Empty;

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

        /// <summary>
        /// 指派给了谁
        /// </summary>
        [Ignore]
        public string AssignedTo { get; set; } = string.Empty;

        /// <summary>
        /// 完成人
        /// </summary>
        [Ignore]
        public string CompletedBy { get; set; } = string.Empty;

        /// <summary>
        /// 任务是否分配给了自己
        /// </summary>
        [Ignore]
        public bool IsOwn { get; set; }

        /// <summary>
        /// 剩余工时
        /// </summary>
        [Ignore]
        public long RemainingWork { get; set; }

        /// <summary>
        /// 完成程度
        /// </summary>
        [Ignore]
        public long DegreeOfCompletion { get; set; }
    }
}
