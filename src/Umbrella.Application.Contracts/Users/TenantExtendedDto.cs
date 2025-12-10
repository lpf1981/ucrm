using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Users
{
    public class TenantExtendedDto : FullAuditedEntityDto<Guid>
    {
        public Guid TenantId { get; set; }

        public Guid PackageId { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        public string ContactName { get; set; }

        /// <summary>
        /// 联系人电话
        /// </summary>
        public string ContactMobile { get; set; }

        /// <summary>
        /// 账户额度
        /// </summary>
        public int AccountLimit { get; set; }

        /// <summary>
        /// 网站
        /// </summary>
        public string? Domain { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }
    }
}
