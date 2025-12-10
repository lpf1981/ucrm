using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Users
{
    public class UserExperienceRecordDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 用户编号
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// 业务类型
        /// </summary>
        public int BusinessType { get; set; }

        /// <summary>
        /// 业务编号
        /// </summary>
        public string BusinessId { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 经验
        /// </summary>
        public int Experience { get; set; }

        /// <summary>
        /// 变更后的经验
        /// </summary>
        public int TotalExperience { get; set; }
    }
}
