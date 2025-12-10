namespace Umbrella.Enums
{
    public enum UserExperienceBusinessTypes
    {
        /// <summary>
        /// 管理员调整
        ADMIN = 0,

        /// <summary>
        /// 邀新奖励
        /// </summary>
        INVITE_REGISTER = 1,

        /// <summary>
        /// 签到奖励
        /// </summary>
        SIGN_IN = 4,

        /// <summary>
        /// 抽奖奖励
        /// </summary>
        LOTTERY = 5,

        /// <summary>
        /// 下单奖励
        /// </summary>
        ORDER_GIVE = 11,

        /// <summary>
        /// 下单奖励（整单取消）
        /// </summary>
        ORDER_GIVE_CANCEL = 12,

        /// <summary>
        /// 下单奖励（单个退款）
        /// </summary>
        ORDER_GIVE_CANCEL_ITEM = 13,
    }
}
