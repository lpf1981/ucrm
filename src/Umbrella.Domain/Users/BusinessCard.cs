using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Users
{
    /// <summary>
    /// 名片
    /// </summary>
    [Serializable]
    [Table("U_BusinessCard")]
    public class BusinessCard : FullAuditedAggregateRoot<Guid>
    {
        public BusinessCard()
        {
        }
        [JsonConstructor]
        public BusinessCard(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// 公司名
        /// </summary>
        [StringLength(128)]
        public string CompanyName { get; set; } = string.Empty;

        /// <summary>
        /// 联系人名
        /// </summary>
        [StringLength(20)]
        public string Contacts { get; set; } = string.Empty;

        /// <summary>
        /// 头像
        /// </summary>
        [StringLength(254)]
        public string HeadImgage { get; set; }=string.Empty;

        /// <summary>
        /// 电话
        /// </summary>
        [Required]
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        /// <summary>
        /// 邮箱
        /// </summary>
        [StringLength(64)]
        public string? Email { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        [StringLength(254)]
        public string Address { get; set; } = string.Empty;

        /// <summary>
        /// 模版ID
        /// </summary>
        public Guid TemplateId { get; set; }

        /// <summary>
        /// logo
        /// </summary>
        [StringLength(254, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string Logo { get; set; } = string.Empty;

        /// <summary>
        /// 简介
        /// </summary>
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

    }
}
