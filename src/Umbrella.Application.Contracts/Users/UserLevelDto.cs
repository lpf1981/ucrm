using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Users
{
    public class UserLevelDto : FullAuditedEntityDto<Guid>
    {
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
