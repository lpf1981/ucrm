/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：创建开发计划的实体类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200331
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：CreateDevelopmentPlanDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 创建开发计划的实体类
    /// </summary>
    public class CreateWorkPlanDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 公司ID
        /// </summary>
        public int CompanyId { get; set; }

        /// <summary>
        /// 计划名
        /// </summary>
        public string PlanName { get; set; } = string.Empty;

        /// <summary>
        /// 计划内容
        /// </summary>
        public string PlanContent { get; set; } = string.Empty;

        /// <summary>
        /// 执行时间
        /// </summary>
        public DateTime? ExecutionTime { get; set; }

        /// <summary>
        /// 计划状态
        /// </summary>
        public string PlanState { get; set; } = string.Empty;

        /// <summary>
        /// 计划编号
        /// </summary>
        public string PlanNumber { get; set; } = string.Empty;

    }
}
