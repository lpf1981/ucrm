using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Users
{
    public class PagedUserLevelRecordDto : PagedResultRequestDto
    {
        /// <summary>
        /// 用户编号
        /// </summary>
        public Guid? UserId { get; set; }

        /// <summary>
        /// 等级编号
        /// </summary>
        public Guid? LevelId { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? EndDate { get; set; }

        public string? Sorting { get; set; }
    }
}
