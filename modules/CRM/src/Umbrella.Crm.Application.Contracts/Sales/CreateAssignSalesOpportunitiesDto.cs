/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：销售机会分配的实体映射
* │　作    者：david.liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20220922
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Sales
* │　类    名：CreateAssignSalesOpportunitiesDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 销售机会分配的实体映射
    /// </summary>
    public class CreateAssignSalesOpportunitiesDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 关联企业ID
        /// </summary>
        public Guid CompanyID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        [MaxLength(100)]
        public string AssignName { get; set; } = string.Empty;

        /// <summary>
        /// 分配用户
        /// </summary>
        public Guid AssignUser { get; set; }

        /// <summary>
        /// 分配时间
        /// </summary>
        public DateTime? AssignTime { get; set; }
    }
}
