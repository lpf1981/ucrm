using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Crm.Settings
{
    public class CustomerSettings
    {
        /// <summary>
        /// 客户数量
        /// </summary>
        public int NumberOfCustomers { get; set; }

        public bool NotifyEnabled { get; set; }

        /// <summary>
        /// 通知天数
        /// </summary>
        public int NotifyDays { get; set; }

        /// <summary>
        /// 是否启用客户公海
        /// </summary>
        public bool Enabled { get; set; }

        /// <summary>
        /// 未跟进放入公海天数
        /// </summary>
        public int ContactExpireDays { get; set; }

        /// <summary>
        /// 未成交放入公海天数
        /// </summary>
        public int DealExpireDays { get; set; }


    }
}
