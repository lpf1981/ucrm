/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：项目文件
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20221014
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Projects
* │　类    名：ProjectDocuments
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
    /// ProjectDocuments:项目文件.
    /// </summary>
    [Serializable]
    [Table("C_M_ProjectDocument")]
    public class ProjectDocument : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public ProjectDocument()
        {
        }
        [JsonConstructor]
        public ProjectDocument(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 项目ID
        /// </summary>
        public Guid ProjectId { get; set; }

        /// <summary>
        /// 保存路径
        /// </summary>
        [StringLength(254)]
        public string Path { get; set; }

        /// <summary>
        /// 文件名
        /// </summary>
        [Display(Name = "文件名")]
        [StringLength(254)]
        public string FileName { get; set; }

        /// <summary>
        /// 原始文件名
        /// </summary>
        [StringLength(254)]
        public string OriginalFileName { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
