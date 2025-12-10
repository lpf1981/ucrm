using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Users
{
    public class PagedRewardPointsHistoryDto : PagedResultRequestDto
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// 店铺ID
        /// </summary>
        public Guid? StoreId { get; set; }

        /// <summary>
        /// 积分的类型
        /// </summary>
        public int? PointType { get; set; }

        /// <summary>
        /// 显示未激活的
        /// </summary>
        public bool ShowNotActivated { get; set; }

        /// <summary>
        /// 订单GUID
        /// </summary>
        public Guid? OrderGuid { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
    }
}
