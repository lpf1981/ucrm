/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：个人执行计划
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200331
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Sales
* │　类    名：CollectionPlan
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
    /// CollectionPlan:个人执行计划实体类.
    /// </summary>
    [Serializable]
    [Table("C_M_CollectionPlan")]
    public class CollectionPlan : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public CollectionPlan()
        {
        }
        [JsonConstructor]
        public CollectionPlan(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 批准人
        /// </summary>
        [StringLength(50)]
        public string Approval { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [StringLength(500)]
        public string Remarks { get; set; }

        /// <summary>
        /// 日期
        /// </summary>
        public DateTime? DueDates { get; set; }

        /// <summary>
        /// 批准的描述
        /// </summary>
        [StringLength(50)]
        public string Entry { get; set; }

        /// <summary>
        /// 发票
        /// </summary>
        [StringLength(500)]
        public string Invoice { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        [StringLength(1000)]
        public string Contents { get; set; }

        /// <summary>
        /// 父ID
        /// </summary>
        public Guid ParentID { get; set; }

        /// <summary>
        /// 付款
        /// </summary>
        [StringLength(20)]
        public string Payment { get; set; }

        /// <summary>
        /// 百分比
        /// </summary>
        public int Percentage { get; set; }

        /// <summary>
        /// 到账金额
        /// </summary>
        public int? ReceivedAmount { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
