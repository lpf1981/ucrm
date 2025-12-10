/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：合同的实体映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200415
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Finances
* │　类    名：ContractDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Finances
{
    /// <summary>
    /// 合同的实体映射
    /// </summary>
    public class ContractDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string ContractName { get; set; } = string.Empty;

        /// <summary>
        /// 编号
        /// </summary>
        public string ContractNumber { get; set; } = string.Empty;

        /// <summary>
        /// 金额
        /// </summary>
        public int? Amount { get; set; }

        /// <summary>
        /// 实收金额
        /// </summary>
        public int? PaidAmount { get; set; }

        /// <summary>
        /// 检测状态
        /// </summary>
        [StringLength(20)]
        public string CheckState { get; set; }

        /// <summary>
        /// 负责人的用户编号
        /// </summary>
        public Guid OwnerUserId { get; set; }

        /// <summary>
        /// 工作流编号
        /// </summary>
        public string? ProcessInstanceId { get; set; }

        /// <summary>
        /// 审批状态
        /// </summary>
        public int AuditStatus;

        /// <summary>
        /// 联系人地址
        /// </summary>
        public string ContactAddress { get; set; } = string.Empty;

        /// <summary>
        /// 联系人邮箱
        /// </summary>
        public string ContactEmail { get; set; } = string.Empty;

        /// <summary>
        /// 联系人ID
        /// </summary>
        public Guid CustomerId { get; set; }

        /// <summary>
        /// 联系人电话
        /// </summary>
        public string CustomerPhone { get; set; } = string.Empty;

        /// <summary>
        /// 联系人姓名
        /// </summary>
        public string CustomerName { get; set; } = string.Empty;

        /// <summary>
        /// 是否开具发票
        /// </summary>
        public bool IsInvoiced { get; set; }

        /// <summary>
        /// 支付类型
        /// </summary>
        public int PaymentType { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public int ContractType { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; } = string.Empty;

        /// <summary>
        /// 销售
        /// </summary>
        public Guid SaleId { get; set; }

        /// <summary>
        /// 签约时间
        /// </summary>
        public DateTime? SigningDate { get; set; }

        /// <summary>
        /// 合约到期时间
        /// </summary>
        public DateTime? ExpirationDate { get; set; }

        /// <summary>
        /// 签约人
        /// </summary>
        public string SigningStaff { get; set; } = string.Empty;

        /// <summary>
        /// 签约人ID
        /// </summary>
        public Guid SigningStaffId { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 状态名
        /// </summary>
        public string StateName { get; set; } = string.Empty;

        /// <summary>
        /// 未审查金额
        /// </summary>
        public int UnreviewedSum { get; set; }

        /// <summary>
        /// 合同销售的产品
        /// </summary>
        public List<ContractProductsDto>? ContractProudcts { get; set; }

        /// <summary>
        /// 收据记录
        /// </summary>
        public List<ReceiptsRecordDto>? ReceiptsRecords { get; set; }

        /// <summary>
        /// 合同附件
        /// </summary>
        public List<ContractAttachmentsDto>? ContractAttachments { get; set; }

    }
}
