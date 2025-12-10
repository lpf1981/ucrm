using System;

namespace Umbrella.Configurations
{
    public class RewardPointsSettings
    {
        public Guid TenantId { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示是否启用奖励积分计划
        /// </summary>
        public bool Enabled { get; set; }

        /// <summary>
        /// 获取或设置奖励积分汇率的值
        /// </summary>
        public int ExchangeRate { get; set; }

        /// <summary>
        /// 获取或设置要使用的最低奖励点数
        /// </summary>
        public int MinimumRewardPointsToUse { get; set; }

        /// <summary>
        /// 获取或设置每个订单要使用的最大奖励点数
        /// </summary>
        public int MaximumRewardPointsToUsePerOrder { get; set; }

        /// <summary>
        /// 获取或设置为注册授予的点数
        /// </summary>
        public int PointsForRegistration { get; set; }

        /// <summary>
        /// 获取或设置授予的注册点数有效的天数
        /// </summary>
        public int RegistrationPointsValidity { get; set; }

        /// <summary>
        /// 获取或设置购买的点数（以主存储货币表示的金额）
        /// </summary>
        public int PointsForPurchases_Amount { get; set; }

        /// <summary>
        /// 获取或设置购买的点数
        /// </summary>
        public int PointsForPurchases_Points { get; set; }

        /// <summary>
        /// 获取或设置授予的购买点数有效的天数
        /// </summary>
        public int PurchasesPointsValidity { get; set; }

        /// <summary>
        /// 获取或设置最低订单总额（不包括运费）以奖励购买点数
        /// </summary>
        public int MinOrderTotalToAwardPoints { get; set; }

        /// <summary>
        /// 获取或设置激活点之前的延迟
        /// </summary>
        public int ActivationDelay { get; set; }

        /// <summary>
        /// 获取或设置激活延迟的时间段
        /// </summary>
        public long ActivationDelayPeriodId { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示是否应显示“将要获取的”消息
        /// </summary>
        public bool DisplayHowMuchWillBeEarned { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示所有门店的所有奖励积分是否累积在一个余额中，并且可以在任何门店中使用。否则，每家店都有自己的奖励积分，只能在该店使用。
        /// </summary>
        public bool PointsAccumulatedForAllStores { get; set; }

        /// <summary>
        /// 获取或设置“我的帐户”页面上奖励积分历史记录的页面大小
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 积分生成方式（不针对购物积分）
        /// </summary>
        public int PointGenerationMethod { get; set; }

        /// <summary>
        /// 积分生成最小值
        /// </summary>
        public int MinSignPoint { get; set; }

        /// <summary>
        /// 积分生成最大值
        /// </summary>
        public int MaxSignPoint { get; set; }

        /// <summary>
        /// 最大连续签到时间
        /// </summary>
        public int MaxContinuitySignDay { get; set; }

        /// <summary>
        /// 首次签到积分
        /// </summary>
        public int FirstSignPoint { get; set; }

        /// <summary>
        /// 连续签到积分
        /// </summary>
        public int ContinuitySignPoint { get; set; }

        /// <summary>
        /// 当前货币
        /// </summary>
        public string PrimaryStoreCurrencyCode { get; set; } = string.Empty;
    }
}
