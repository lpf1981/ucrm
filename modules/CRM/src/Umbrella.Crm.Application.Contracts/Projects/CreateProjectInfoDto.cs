/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：创建项目的实体映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20220922
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Projects
* │　类    名：CreateProjectInfoDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Projects
{
    /// <summary>
    /// 创建项目的实体映射
    /// </summary>
    public class CreateProjectInfoDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 项目名
        /// </summary>
        [MaxLength(254)]
        public string ProjectName { get; set; } = string.Empty;

        /// <summary>
        /// 项目代号
        /// </summary>
        [MaxLength(128)]
        public string ProjectCode { get; set; } = string.Empty;

        /// <summary>
        /// 项目开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 项目结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 预计投入人数
        /// </summary>
        public int EstimatedNumber { get; set; }

        /// <summary>
        /// 预计工时
        /// </summary>
        public long EstimatedTime { get; set; }

        /// <summary>
        /// 团队名称
        /// </summary>
        [MaxLength(254)]
        public string TeamName { get; set; } = string.Empty;

        /// <summary>
        /// 关联的合同
        /// </summary>
        public Guid? ContractId { get; set; }

        /// <summary>
        /// 关联的计划ID
        /// </summary>
        public Guid? PlanId { get; set; }

        /// <summary>
        /// 项目描述
        /// </summary>
        [MaxLength(2000)]
        public string ProjectDescribe { get; set; } = string.Empty;

        /// <summary>
        /// 是否公开,0,不显示，1，只允许关联的团队  2，只允许特定用户
        /// </summary>
        public int PublicTypes { get; set; }

        /// <summary>
        /// 指定的用户
        /// </summary>
        [MaxLength(4000)]
        public string SpecifyUser { get; set; } = string.Empty;

        /// <summary>
        /// 关联的子项目
        /// </summary>
        public virtual List<CreateProjectItemsDto>? ProjectItems { get; set; }

        /// <summary>
        /// 项目团队
        /// </summary>
        public virtual List<CreateProjectTeamDto>? ProjectTeams { get; set; }

    }
}
