using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Users
{
    /// <summary>
    /// 用户银行卡信息
    /// </summary>
    [Serializable]
    [Table("U_UserBankCard")]
    public class UserBankCard : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public UserBankCard()
        {
        }
        [JsonConstructor]
        public UserBankCard(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 用户ID
        /// </summary>
        [Display(Name = "用户ID")]
        [Required(ErrorMessage = "请输入{0}")]
        public Guid UserId { get; set; }

        /// <summary>
        /// 银行名称
        /// </summary>
        [Display(Name = "银行名称")]
        [StringLength(60, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string BankName { get; set; }

        /// <summary>
        /// 银行缩写
        /// </summary>
        [Display(Name = "银行缩写")]
        [StringLength(12, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string BankCode { get; set; }

        /// <summary>
        /// 账号地区ID
        /// </summary>
        [Display(Name = "账号地区ID")]
        [Required(ErrorMessage = "请输入{0}")]
        public Guid BankAreaId { get; set; }

        /// <summary>
        /// 开户行
        /// </summary>
        [Display(Name = "开户行")]
        [StringLength(255, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string AccountBank { get; set; }

        /// <summary>
        /// 账户名
        /// </summary>
        [Display(Name = "账户名")]
        [StringLength(60, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string AccountName { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        [Display(Name = "卡号")]
        [StringLength(30, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string CardNumber { get; set; }

        /// <summary>
        /// 银行卡类型
        /// </summary>
        [Display(Name = "银行卡类型")]
        [Required(ErrorMessage = "请输入{0}")]
        public int CardType { get; set; }

        /// <summary>
        /// 默认卡
        /// </summary>
        [Display(Name = "默认卡")]
        [Required(ErrorMessage = "请输入{0}")]
        public bool IsDefault { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
