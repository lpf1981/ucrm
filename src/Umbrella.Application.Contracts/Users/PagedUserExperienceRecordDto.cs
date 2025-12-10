using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Users
{
    public class PagedUserExperienceRecordDto : PagedResultRequestDto
    {
        /// <summary>
        /// 用户编号
        /// </summary>
        public Guid? UserId { get; set; }

        /// <summary>
        /// 业务编号
        /// </summary>
        public string BusinessId { get; set; }

        /// <summary>
        /// 业务类型
        /// </summary>
        public int? BusinessType { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndDate { get; set; }

        public string? Sorting { get; set; }
    }
}
