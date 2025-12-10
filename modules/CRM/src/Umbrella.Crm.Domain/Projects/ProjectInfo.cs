/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：项目
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20221014
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Projects
* │　类    名：Project
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Umbrella.Crm.Enums;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Projects
{
    /// <summary>
    /// Project:项目.
    /// </summary>
    [Serializable]
    [Table("C_M_ProjectInfo")]
    public class ProjectInfo : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public ProjectInfo()
        {
        }
        [JsonConstructor]
        public ProjectInfo(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 项目名
        /// </summary>
        [Required]
        [StringLength(254)]
        public string ProjectName { get; set; }

        /// <summary>
        /// 项目代号
        /// </summary>
        [Required]
        [StringLength(128)]
        public string ProjectCode { get; set; }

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
        [StringLength(2000)]
        public string ProjectDescribe { get; set; }

        /// <summary>
        /// 是否公开,0,不显示，1，只允许关联的团队  2，只允许特定用户
        /// </summary>
        public int PublicTypes { get; set; }

        /// <summary>
        /// 指定的用户
        /// </summary>
        [StringLength(4000)]
        public string SpecifyUser { get; set; }

        /// <summary>
        /// 项目状态
        /// </summary>
        public ProjectStateTypes ProjectState { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 关联的子项目
        /// </summary>
        [ForeignKey("ProjectId")]
        public virtual List<ProjectItems> ProjectItems { get; set; }

        /// <summary>
        /// 项目团队
        /// </summary>
        [StringLength(254)]
        public virtual List<ProjectItems>  AddressAttributes { get; set; }
    }
}
