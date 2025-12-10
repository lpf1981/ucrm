/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：合同收款记录
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200511
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Finances
* │　类    名：ReceiptsRecord
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Finances
{
    /// <summary>
    /// ReceiptsRecord:合同收款记录.
    /// </summary>
    [Serializable]
    [Table("C_M_ReceiptsRecord")]
    public class ReceiptsRecord : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public ReceiptsRecord()
        {
        }
        [JsonConstructor]
        public ReceiptsRecord(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 收款时间
        /// </summary>
        public DateTime? ReceiptDate { get; set; }

        /// <summary>
        /// 回款编号
        /// </summary>
        [StringLength(250)]
        public string ReceiptsNo { get; set; }

        /// <summary>
        /// 合同id
        /// </summary>
        public Guid? ContractId { get; set; }

        /// <summary>
        /// 关联的计划ID
        /// </summary>
        public Guid? PlanId { get; set; }

        /// <summary>
        /// 客户编号
        /// </summary>
        public Guid? CustomerId { get; set; }

        /// <summary>
        /// 负责人编号
        /// </summary>
        public Guid? OwnerUserId { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public int PaymentType { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// 详情
        /// </summary>
        [StringLength(500)]
        public string Remarks { get; set; }

        /// <summary>
        /// 是否开具发票
        /// </summary>
        public bool IsInvoiced { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 审核意见
        /// </summary>
        [StringLength(500)]
        public string AuditRemarks { get; set; }

        /// <summary>
        /// 审核人ID
        /// </summary>
        public Guid? AuditerId { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        public DateTime AuditTime { get; set; }

        /// <summary>
        /// 工作流编号
        /// </summary>
        public string ProcessInstanceId { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
