using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Users
{
    /// <summary>
    /// 用户提现记录
    /// </summary>
    [Serializable]
    [Table("U_UserToCashHistory")]
    public class UserToCashHistory : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public UserToCashHistory()
        {
        }
        [JsonConstructor]
        public UserToCashHistory(Guid id)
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
        /// 提现金额
        /// </summary>
        [Display(Name = "提现金额")]
        [Required(ErrorMessage = "请输入{0}")]
        public int Amount { get; set; }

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
        public Guid AreaId { get; set; }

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
        /// 提现服务费
        /// </summary>
        [Display(Name = "提现服务费")]
        [Required(ErrorMessage = "请输入{0}")]
        public int Withdrawals { get; set; }

        /// <summary>
        /// 提现状态
        /// </summary>
        [Display(Name = "提现状态")]
        [Required(ErrorMessage = "请输入{0}")]
        public int Status { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
