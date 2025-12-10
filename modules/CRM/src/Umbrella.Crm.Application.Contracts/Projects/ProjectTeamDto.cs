/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：项目组的映射类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20221026
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Projects.Dto
* │　类    名：ProjectTeamDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Projects
{
    /// <summary>
    /// 项目团队的映射类
    /// </summary>
    public class ProjectTeamDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 项目团队
        /// </summary>
        [Required]
        public Guid ProjectId { get; set; }

        /// <summary>
        /// 项目名
        /// </summary>
        public string ProjectName { get; set; } = string.Empty;

        /// <summary>
        /// 项目开始时间
        /// </summary>
        public DateTime ProjectStartTime { get; set; }

        /// <summary>
        /// 项目结束时间
        /// </summary>
        public DateTime ProjectEndTime { get; set; }

        /// <summary>
        /// 项目工时
        /// </summary>
        public long ProjectWorkTime { get; set; }

        /// <summary>
        /// 团队名
        /// </summary>
        [StringLength(254)]
        public string TeamName { get; set; } = string.Empty;

        /// <summary>
        /// 团队描述
        /// </summary>
        public string TeamDescription { get; set; } = string.Empty;

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 团队成员
        /// </summary>
        public virtual List<ProjectTeamMemberDto>? ProjectTeamMembers { get; set; }
    }
}
