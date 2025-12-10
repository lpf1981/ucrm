using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Umbrella.Users
{
    /// <summary>
    /// 用户等级
    /// </summary>
    [Serializable]
    [Table("U_UserLevel")]
    public class UserLevel : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public UserLevel()
        {
        }
        [JsonConstructor]
        public UserLevel(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 等级名称
        /// </summary>
        public string LevelName { get; set; }

        /// <summary>
        /// 等级
        /// </summary>
        public int Level { get; set; }

        /// <summary>
        /// 等级图标
        /// </summary>
        public string Icon { get; set; }


        /// <summary>
        /// 升级经验
        /// </summary>
        public int Experience { get; set; }

        /// <summary>
        /// 享受折扣
        /// </summary>
        public int DiscountPercent { get; set; }

        /// <summary>
        /// 等级背景图
        /// </summary>
        public string BackgroundUrl { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
