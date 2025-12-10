using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Users
{
    /// <summary>
    /// 用户余额记录表
    /// </summary>
    [Serializable]
    [Table("U_UserBalanceHistory")]
    public class UserBalanceHistory : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public UserBalanceHistory()
        {
        }
        [JsonConstructor]
        public UserBalanceHistory(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 用户id
        /// </summary>
        [Display(Name = "用户id")]
        [Required(ErrorMessage = "请输入{0}")]
        public Guid UserId { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        [Display(Name = "类型")]
        [Required(ErrorMessage = "请输入{0}")]
        public int BalanceType { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        [Display(Name = "金额")]
        [Required(ErrorMessage = "请输入{0}")]
        public int Amount { get; set; }

        /// <summary>
        /// 余额
        /// </summary>
        [Display(Name = "余额")]
        [Required(ErrorMessage = "请输入{0}")]
        public int Balance { get; set; }

        /// <summary>
        /// 资源id
        /// </summary>
        [Display(Name = "资源id")]
        [StringLength(20, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public Guid SourceId { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [Display(Name = "描述")]
        [StringLength(200, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string? Describe { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
