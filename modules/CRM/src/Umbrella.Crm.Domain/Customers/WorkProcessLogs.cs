/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：工作流程
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200610
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：WorkProcess
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// WorkProcessLogs:工作流程记录.
    /// </summary>
    [Serializable]
    [Table("C_M_WorkProcessLogs")]
    public class WorkProcessLogs : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public WorkProcessLogs()
        {
        }
        [JsonConstructor]
        public WorkProcessLogs(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 租户id
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 处理人ID
        /// </summary>
        public Guid HandlerId { get; set; }
    }
}
