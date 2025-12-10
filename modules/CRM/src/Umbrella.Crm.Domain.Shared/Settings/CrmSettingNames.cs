using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Crm.Settings
{
    public static class CrmSettingNames
    {
        /// <summary>
        /// 用户数量设置
        /// </summary>
        public const string NumberOfCustomers = "Umbrella.CrmSettings.NumberOfCustomers";

        /// <summary>
        /// 是否开启提前提醒
        /// </summary>
        public const string NotifyEnabled = "Umbrella.CrmSettings.NotifyEnabled";

        /// <summary>
        /// 通知天数
        /// </summary>
        public const string NotifyDays = "Umbrella.CrmSettings.NotifyDays";

        /// <summary>
        /// 是否启用客户公海
        /// </summary>
        public const string Enabled = "Umbrella.CrmSettings.Enabled";

        /// <summary>
        /// 未跟进放入公海天数
        /// </summary>
        public const string ContactExpireDays = "Umbrella.CrmSettings.ContactExpireDays";

        /// <summary>
        /// 未成交放入公海天数
        /// </summary>
        public const string DealExpireDays = "Umbrella.CrmSettings.DealExpireDays";

    }
}
