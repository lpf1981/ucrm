/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：开发计划实体类.
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200422
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Sales
* │　类    名：CustomerShared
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
    /// DevelopmentPlan:开发计划实体类.
    /// </summary>
    [Serializable]
    [Table("C_M_DevelopmentPlan")]
    public class DevelopmentPlan : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public DevelopmentPlan()
        {
        }
        [JsonConstructor]
        public DevelopmentPlan(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 公司ID
        /// </summary>
        public Guid CompanyId { get; set; }

        /// <summary>
        /// 计划名
        /// </summary>
        [StringLength(200)]
        public string PlanName { get; set; }

        /// <summary>
        /// 计划内容
        /// </summary>
        [StringLength(2000)]
        public string PlanContent { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        public DateTime? ExecutionTime { get; set; }

        /// <summary>
        /// 计划状态
        /// </summary>
        [StringLength(20)]
        public string PlanState { get; set; }

        /// <summary>
        /// 计划编号
        /// </summary>
        [StringLength(64)]
        public string PlanNumber { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
