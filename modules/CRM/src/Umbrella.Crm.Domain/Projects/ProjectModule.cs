/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：项目的模块
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20221014
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Projects
* │　类    名：ProjectModule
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
    /// ProjectItems:项目的模块.
    /// </summary>
    [Serializable]
    [Table("C_M_ProjectModule")]
    public class ProjectModule : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public ProjectModule()
        {
        }
        [JsonConstructor]
        public ProjectModule(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 模块名
        /// </summary>
        [StringLength(254)]
        [Required]
        public string ModuleName { get; set; }

        /// <summary>
        /// 所属项目
        /// </summary>
        public Guid ProjectId { get; set; }

        /// <summary>
        /// 模块描述
        /// </summary>
        [StringLength(2000)]
        public string ModuleDescribe { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
