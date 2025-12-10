using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// Tasks:工作计划类.
    /// </summary>
    [Serializable]
    [Table("C_M_WorkPlan")]
    public class WorkPlan : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public WorkPlan()
        {
        }
        [JsonConstructor]
        public WorkPlan(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 计划关联的项目ID
        /// </summary>
        public Guid? ProjectId { get; set; }

        /// <summary>
        /// 计划关联的工作流ID
        /// </summary>
        public Guid? WorkProcessId { get;}

        /// <summary>
        /// 关联的任务ID
        /// </summary>
        public Guid? TaskId { get; set; }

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
        /// 预计开始时间(日)
        /// </summary>
        public DateTime EstimatedStartTime { get; set; }

        /// <summary>
        /// 预计结束时间（日）
        /// </summary>
        public DateTime EstimatedEndTime { get; set; }

        /// <summary>
        /// 预计时长（分钟）
        /// </summary>
        public int EstimatedDuration { get; set; }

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
