/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：合同缴费记录的实体映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200513
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Finances
* │　类    名：ReceiptsRecordDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Finances
{
    /// <summary>
    /// 合同缴费记录的实体映射
    /// </summary>
    public class ReceiptsRecordDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 收款时间
        /// </summary>
        public DateTime? ReceiptDate { get; set; }

        /// <summary>
        /// 回款编号
        /// </summary>
        [MaxLength(250)]
        public string ReceiptsNo { get; set; }

        /// <summary>
        /// 合同id
        /// </summary>
        public Guid? ContractId { get; }

        /// <summary>
        /// 关联的计划ID
        /// </summary>
        public Guid? PlanId { get; set; }

        /// <summary>
        /// 客户编号
        /// </summary>
        public Guid? CustomerId { get; }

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
        [MaxLength(500)]
        public string? Remarks { get; set; }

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
        [MaxLength(500)]
        public string? AuditRemarks { get; set; }

        /// <summary>
        /// 审核人ID
        /// </summary>
        public Guid? AuditerId { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        public DateTime AuditTime { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
