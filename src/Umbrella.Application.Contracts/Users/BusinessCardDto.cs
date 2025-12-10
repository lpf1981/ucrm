using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Users
{
    public class BusinessCardDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// 公司名
        /// </summary>
        [MaxLength(128)]
        public string CompanyName { get; set; } = string.Empty;

        /// <summary>
        /// 联系人名
        /// </summary>
        [MaxLength(20)]
        public string Contacts { get; set; } = string.Empty;

        /// <summary>
        /// 头像
        /// </summary>
        [MaxLength(254)]
        public string HeadImgage { get; set; } = string.Empty;

        /// <summary>
        /// 电话
        /// </summary>
        [Required]
        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        /// <summary>
        /// 邮箱
        /// </summary>
        [MaxLength(64)]
        public string? Email { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        [MaxLength(254)]
        public string Address { get; set; } = string.Empty;

        /// <summary>
        /// 模版ID
        /// </summary>
        public Guid TemplateId { get; set; }

        /// <summary>
        /// logo
        /// </summary>
        public string Logo { get; set; } = string.Empty;

        /// <summary>
        /// 简介
        /// </summary>
        [MaxLength(2000)]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
