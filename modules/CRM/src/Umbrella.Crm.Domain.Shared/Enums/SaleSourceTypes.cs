using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Crm.Enums
{
    public enum SaleSourceTypes
    {
        /// <summary>
        /// 网络
        /// </summary>
        Network = 1,
        /// <summary>
        /// 直销
        /// </summary>
        DirectSales=2,
        /// <summary>
        /// 经销商
        /// </summary>
        Dealer=3,
        /// <summary>
        /// 代理商
        /// </summary>
        Agent=4,
        /// <summary>
        /// 电话营销
        /// </summary>
        Telephone=5,

        /// <summary>
        /// 客户转介绍
        /// </summary>
        Recommend=6,

        /// <summary>
        /// 其他
        /// </summary>
        Other=99
    }
}
