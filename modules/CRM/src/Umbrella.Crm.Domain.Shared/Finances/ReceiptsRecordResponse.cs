using System;
using System.ComponentModel.DataAnnotations;

namespace Umbrella.Crm.Finances
{
    public class ReceiptsRecordResponse
    {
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

        /// <summary>
        /// 检测状态
        /// </summary>
        [StringLength(20)]
        public string? CheckState { get; set; } = string.Empty;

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
        /// 销售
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
        public string SigningStaff { get; set; } = string.Empty;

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
    }
}
