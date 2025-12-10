using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Umbrella.Enums
{
    public enum LoginTypes
    {
        /// <summary>
        /// 普通
        /// </summary>
        [Description("普通")]
        Common = 1,

        /// <summary>
        /// 短信
        /// </summary>
        [Description("短信")]
        Sms = 2,

        /// <summary>
        /// 微信小程序拉取手机号
        /// </summary>
        [Description("微信小程序拉取手机号")]
        WeChatPhoneNumber = 3,
    }
}
