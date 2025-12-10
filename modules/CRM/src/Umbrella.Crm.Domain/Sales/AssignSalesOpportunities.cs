/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：销售机会分配的实体类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200331
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Sales
* │　类    名：ApplySalesOpportunities
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// AssignSalesOpportunities：销售机会分配实体类.
    /// </summary>
    [Serializable]
    [Table("C_M_AssignSalesOpportunities")]
    public class AssignSalesOpportunities : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public AssignSalesOpportunities()
        {
        }
        [JsonConstructor]
        public AssignSalesOpportunities(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 关联企业ID
        /// </summary>
        public Guid CompanyID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        [StringLength(100)]
        public string AssignName { get; set; }

        /// <summary>
        /// 分配用户
        /// </summary>
        public Guid AssignUser { get; set; }

        /// <summary>
        /// 分配时间
        /// </summary>
        public DateTime? AssignTime { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
