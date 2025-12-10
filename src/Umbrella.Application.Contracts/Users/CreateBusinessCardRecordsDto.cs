using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Users
{

    public class CreateBusinessCardRecordsDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 名片ID
        /// </summary>
        public Guid BusinessCardId { get; set; }

        /// <summary>
        /// 通过分享记录进来查看
        /// </summary>
        public Guid? SharedId { get; set; }

        /// <summary>
        /// 日期(yyyy-mmm-dd)，按天统计查询数量
        /// </summary>
        [StringLength(20)]
        public string DateName { get; set; }

        /// <summary>
        /// 查看次数
        /// </summary>
        public int Total { get; set; }

        /// <summary>
        /// 记录详情
        /// </summary>
        public string RecordDetails { get; set; }

        public Guid UserId { get; set; }
        public string UserName { get; set; }
    }
}
