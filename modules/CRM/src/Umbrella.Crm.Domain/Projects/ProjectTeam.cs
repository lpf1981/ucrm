/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：项目团队
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20221014
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Projects
* │　类    名：ProjectIteam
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
    /// Project:项目团队
    /// </summary>
    [Serializable]
    [Table("C_M_ProjectTeam")]
    public class ProjectTeam : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public ProjectTeam()
        {
        }
        [JsonConstructor]
        public ProjectTeam(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 项目团队
        /// </summary>
        [Required]
        public Guid ProjectId { get; set; }

        /// <summary>
        /// 团队名
        /// </summary>
        [StringLength(254)]
        public string TeamName { get; set; }

        /// <summary>
        /// 团队描述
        /// </summary>
        public string TeamDescription { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 团队成员
        /// </summary>
        public virtual List<ProjectTeamMember> ProjectTeamMembers { get; set; }
    }
}
