/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：创建合同缴费记录的实体映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200415
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Finances
* │　类    名：CreateReceiptsRecordDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Finances
{
    /// <summary>
    /// 创建合同缴费记录的实体映射
    /// </summary>
    public class CreateReceiptsRecordDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 收款时间
        /// </summary>
        public DateTime? ReceiptDate { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public int PaymentType { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// 计划ID
        /// </summary>
        public Guid? PlanId { get; set; }

        /// <summary>
        /// 详情
        /// </summary>
        [StringLength(500)]
        public string Remarks { get; set; } = string.Empty;

        /// <summary>
        /// 是否开具发票
        /// </summary>
        public bool IsInvoiced { get; set; }

    }
}
