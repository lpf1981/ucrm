/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：项目组成员的映射类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20221026
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Projects
* │　类    名：ProjectTeamMembersDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Projects
{
    /// <summary>
    /// 项目组成员的映射类
    /// </summary>
    public class ProjectTeamMemberDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 是否管理人员
        /// </summary>
        public bool IsManager { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// 项目ID
        /// </summary>
        public Guid ProjectId { get; set; }

        /// <summary>
        /// 项目团队ID
        /// </summary>
        public Guid AddressAttributeId { get; set; }

        /// <summary>
        /// 组名
        /// </summary>
        [StringLength(254)]
        public string TeamRoleName { get; set; } = string.Empty;

        /// <summary>
        /// 加入时间
        /// </summary>
        public DateTime JoinTime { get; set; }

        /// <summary>
        /// 退出时间
        /// </summary>
        public DateTime? LeftTime { get; set; }

        /// <summary>
        /// 可用工时
        /// </summary>
        public long AvailableWorkForDay { get; set; }

        /// <summary>
        /// 总工时
        /// </summary>
        public long TotalWork { get; set; }

        /// <summary>
        /// 原本总工时
        /// </summary>
        public long OriginalTotalWork { get; set; }

        /// <summary>
        /// 是否包含周末
        /// </summary>
        public bool IncludeWeekend { get; set; }
    }
}
