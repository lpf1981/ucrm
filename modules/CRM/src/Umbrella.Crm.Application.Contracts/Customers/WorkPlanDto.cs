/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：开发计划的实体类的映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200331
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：DevelopmentPlanDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 开发计划的实体类的映射
    /// </summary>
    public class WorkPlanDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 公司ID
        /// </summary>
        public Guid CompanyId { get; set; }

        /// <summary>
        /// 计划名
        /// </summary>
        [MaxLength(200)]
        public string PlanName { get; set; } = string.Empty;

        /// <summary>
        /// 计划内容
        /// </summary>
        [MaxLength(2000)]
        public string PlanContent { get; set; } = string.Empty;

        /// <summary>
        /// 执行时间
        /// </summary>
        public DateTime? ExecutionTime { get; set; }

        /// <summary>
        /// 计划状态
        /// </summary>
        [MaxLength(20)]
        public string PlanState { get; set; } = string.Empty;

        /// <summary>
        /// 计划编号
        /// </summary>
        [MaxLength(64)]
        public string PlanNumber { get; set; } = string.Empty;

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
