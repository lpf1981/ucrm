using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Crm.Settings
{
    public static class CustomerSettingNames
    {
        /// <summary>
        /// 用户数量设置
        /// </summary>
        public const string NumberOfCustomers = "CrmSettings.Customer.NumberOfCustomers";

        /// <summary>
        /// 是否开启提前提醒
        /// </summary>
        public const string NotifyEnabled = "CrmSettings.Customer.NotifyEnabled";

        /// <summary>
        /// 通知天数
        /// </summary>
        public const string NotifyDays = "CrmSettings.Customer.NotifyDays";

        /// <summary>
        /// 是否启用客户公海
        /// </summary>
        public const string Enabled = "CrmSettings.Customer.Enabled";

        /// <summary>
        /// 未跟进放入公海天数
        /// </summary>
        public const string ContactExpireDays = "CrmSettings.Customer.ContactExpireDays";

        /// <summary>
        /// 未成交放入公海天数
        /// </summary>
        public const string DealExpireDays = "CrmSettings.Customer.DealExpireDays";

    }
}
