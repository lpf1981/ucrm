using System;

namespace Umbrella.Statistics
{
    public class MemberAreaStatisticsModel
    {
        /// <summary>
        /// 省份编号
        /// </summary>
        public Guid AreaId { get; set; }

        /// <summary>
        /// 省份名称
        /// </summary>
        public string AreaName { get; set; }

        /// <summary>
        /// 会员数量
        /// </summary>
        public int UserCount { get; set; }

        /// <summary>
        /// 下单的会员数量
        /// </summary>
        public int OrderCreateUserCount { get; set; }

        /// <summary>
        /// 支付订单的会员数量
        /// </summary>
        public int OrderPayUserCount { get; set; }

        /// <summary>
        /// 订单支付金额，单位：分
        /// </summary>
        public int OrderPayPrice { get; set; }
    }
}
