using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Users
{
    public class UserLevelRecordDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 用户编号
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// 等级编号
        /// </summary>
        public Guid LevelId { get; set; }

        /// <summary>
        /// 会员等级
        /// </summary>
        public int Level { get; set; }

        /// <summary>
        /// 享受折扣
        /// </summary>
        public int DiscountPercent { get; set; }

        /// <summary>
        /// 升级经验
        /// </summary>
        public int Experience { get; set; }

        /// <summary>
        /// 会员此时的经验
        /// </summary>
        public int UserExperience { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
