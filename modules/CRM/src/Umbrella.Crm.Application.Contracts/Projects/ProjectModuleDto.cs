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
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Projects
{
    /// <summary>
    /// ProjectItemsDto:项目的子项目.
    /// </summary>
    public class ProjectModuleDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 模块名
        /// </summary>
        [MaxLength(254)]
        [Required]
        public string ModuleName { get; set; } = string.Empty;

        /// <summary>
        /// 所属项目
        /// </summary>
        public Guid ProjectId { get; set; }

        /// <summary>
        /// 模块描述
        /// </summary>
        [MaxLength(2000)]
        public string ModuleDescribe { get; set; } = string.Empty;

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
