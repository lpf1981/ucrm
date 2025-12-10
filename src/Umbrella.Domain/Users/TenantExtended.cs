using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;

namespace Umbrella.Users
{
    /// <summary>
    /// 租户的扩展信息
    /// </summary>
    [Serializable]
    [Table("U_TenantExtended")]
    public class TenantExtended : FullAuditedAggregateRoot<Guid>
    {
        public TenantExtended()
        {
        }
        [JsonConstructor]
        public TenantExtended(Guid id)
        {
            Id = id;
        }
        public Guid TenantId { get; set; }

        public Guid PackageId { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        [StringLength(100, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string ContactName { get; set; }

        /// <summary>
        /// 联系人电话
        /// </summary>
        [StringLength(50, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string ContactMobile { get; set; }

        /// <summary>
        /// 账户额度
        /// </summary>
        public int AccountLimit { get; set; }

        /// <summary>
        /// 网站
        /// </summary>
        [StringLength(254, ErrorMessage = "【{0}】不能超过{1}字符长度")]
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
