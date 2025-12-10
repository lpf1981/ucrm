using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Users
{
    public class CreateBusinessCardSharedDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 分享的名片ID
        /// </summary>
        public Guid BusinessCardId { get; set; }

        /// <summary>
        /// 分享人ID
        /// </summary>
        public Guid Shareder { get; set; }

        /// <summary>
        /// 转分享的ID
        /// </summary>
        public Guid? TransferID { get; set; }

        /// <summary>
        /// 时间（按天统计）
        /// </summary>
        public string DateName { get; set; }

        /// <summary>
        /// 分享的次数
        /// </summary>
        public int SharedNum { get; set; }

        /// <summary>
        /// 记录详情
        /// </summary>
        public string RecordDetails { get; set; }

        public Guid? UserId { get; set; }
        public string UserName { get; set; }
    }
}
