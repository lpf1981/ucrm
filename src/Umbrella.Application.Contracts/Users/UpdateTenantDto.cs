using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Users
{
    public class UpdateTenantDto : EntityDto<Guid>
    {
        /// <summary>
        /// 租户名
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 租户账户名
        /// </summary>
        public string? UserName { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string? Password { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        public string ContactName { get; set; }

        /// <summary>
        /// 电话
        /// </summary>
        public string? ContactMobile { get; set; }
        public bool? IsActive { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int? Status { get; set; }

        /// <summary>
        /// 域名
        /// </summary>
        public string? Domain { get; set; }

        /// <summary>
        /// 包ID
        /// </summary>
        public Guid? PackageId { get; set; }
        public string? PackageName { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime? ExpireTime { get; set; }

        /// <summary>
        /// 账户额度
        /// </summary>
        public int AccountCount { get; set; }
        public DateTime CreateTime { get; set; }
    }
}
