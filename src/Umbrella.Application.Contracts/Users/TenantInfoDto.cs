using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Users
{
    public class TenantInfoDto : FullAuditedEntityDto<Guid>
    {
        public bool Success { get; set; }

        /// <summary>
        /// 租户名
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// 标准租户名
        /// </summary>
        public string? NormalizedName { get; set; }

        /// <summary>
        /// 是否激活
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// 租户包ID
        /// </summary>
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
        public int AccountCount { get; set; }

        /// <summary>
        /// 网站
        /// </summary>
        public string Domain { get; set; }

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
