/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：合同的实体类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200331
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Finances
* │　类    名：Contacts
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Finances
{
    /// <summary>
    /// Contract:合同实体类.
    /// </summary>
    [Serializable]
    [Table("C_M_Contract")]
    public class Contract : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Contract()
        {
        }
        [JsonConstructor]
        public Contract(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 名称
        /// </summary>
        [Required]
        [StringLength(500)]
        public string ContractName { get; set; } = string.Empty;

        /// <summary>
        /// 编号
        /// </summary>
        [Required]
        [StringLength(254)]
        public string ContractNumber { get; set; } = string.Empty;

        /// <summary>
        /// 金额
        /// </summary>
        public int? Amount { get; set; }

        /// <summary>
        /// 实收金额
        /// </summary>
        public int? PaidAmount { get; set; }

        public int? DiscountPercent { get; set; }
        /// <summary>
        /// 检测状态
        /// </summary>
        [StringLength(20)]
        public string? CheckState { get; set; } = string.Empty;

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
        [StringLength(100)]
        public string ContactAddress { get; set; } = string.Empty;

        /// <summary>
        /// 联系人邮箱
        /// </summary>
        [StringLength(50)]
        public string ContactEmail { get; set; } = string.Empty;

        /// <summary>
        /// 联系人ID
        /// </summary>
        public Guid? CustomerId { get; set; }

        /// <summary>
        /// 联系人电话
        /// </summary>
        [StringLength(20)]
        public string CustomerPhone { get; set; } = string.Empty;

        /// <summary>
        /// 联系人姓名
        /// </summary>
        [StringLength(50)]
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
        [StringLength(500)]
        public string Remarks { get; set; } = string.Empty;

        /// <summary>
        /// 公司签约人
        /// </summary>
        public Guid? SignUserId { get; set; }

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
        [StringLength(50)]
        public string? SigningStaff { get; set; } = string.Empty;

        /// <summary>
        /// 签约人ID
        /// </summary>
        public Guid? SigningStaffId { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 租户
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 商机编号，非必须
        /// </summary>
        public Guid? BusinessId { get; set; }

        /// <summary>
        /// 合同销售的产品
        /// </summary>
        public List<ContractProducts> ContractProducts { get; set; } = new List<ContractProducts>();

        /// <summary>
        /// 收据和记录
        /// </summary>
        public List<ReceiptsRecord> ReceiptsRecords { get; set; } = new List<ReceiptsRecord>();

        /// <summary>
        /// 合同附件
        /// </summary>
        public List<ContractAttachments> ContractAttachments { get; set; } = new List<ContractAttachments>();
    }
}
