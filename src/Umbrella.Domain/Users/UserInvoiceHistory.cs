using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Users
{
    /// <summary>
    /// 发票信息
    /// </summary>
    [Serializable]
    [Table("U_UserInvoiceHistory")]
    public class UserInvoiceHistory : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public UserInvoiceHistory()
        {
        }
        [JsonConstructor]
        public UserInvoiceHistory(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 开票类型
        /// </summary>
        [Display(Name = "开票类型")]
        [Required(ErrorMessage = "请输入{0}")]
        public int BillingType { get; set; }

        /// <summary>
        /// 资源ID
        /// </summary>
        [Display(Name = "资源ID")]
        [StringLength(32, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public Guid SourceId { get; set; }

        /// <summary>
        /// 所属用户ID
        /// </summary>
        [Display(Name = "所属用户ID")]
        [Required(ErrorMessage = "请输入{0}")]
        public Guid UserId { get; set; }

        /// <summary>
        /// 发票类型
        /// </summary>
        [Display(Name = "发票类型")]
        [Required(ErrorMessage = "请输入{0}")]
        public int InvoiceType { get; set; }

        /// <summary>
        /// 发票抬头
        /// </summary>
        [Display(Name = "发票抬头")]
        [Required(ErrorMessage = "请输入{0}")]
        [StringLength(255, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string InvoiceTitle { get; set; }

        /// <summary>
        /// 发票税号
        /// </summary>
        [Display(Name = "发票税号")]
        [Required(ErrorMessage = "请输入{0}")]
        [StringLength(32, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string TaxNumber { get; set; }

        /// <summary>
        /// 发票金额
        /// </summary>
        [Display(Name = "发票金额")]
        [Required(ErrorMessage = "请输入{0}")]
        public int Amount { get; set; }

        /// <summary>
        /// 开票状态
        /// </summary>
        [Display(Name = "开票状态")]
        [Required(ErrorMessage = "请输入{0}")]
        public int Status { get; set; }

        /// <summary>
        /// 开票备注
        /// </summary>
        [Display(Name = "开票备注")]
        [StringLength(2000, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string Remarks { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
