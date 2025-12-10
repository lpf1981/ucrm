using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Users
{
    public class BusinessCardRecordsDto : FullAuditedEntityDto<Guid>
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
    }
}
