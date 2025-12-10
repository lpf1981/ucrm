using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Crm.Enums
{
    public enum DataTypes
    {
        /// <summary>
        /// 线索
        /// </summary>
        CRM_CLUE = 1,

        /// <summary>
        /// 客户
        /// </summary>
        CRM_CUSTOMER=2,

        /// <summary>
        /// 联系人
        /// </summary>
        CRM_CONTACT=3,

        /// <summary>
        /// 商机
        /// </summary>
        CRM_BUSINESS=4,

        /// <summary>
        /// 合同
        /// </summary>
        CRM_CONTRACT =5,

        /// <summary>
        /// 产品
        /// </summary>
        CRM_PRODUCT=6,

        /// <summary>
        /// 回款
        /// </summary>
        CRM_RECEIVABLE=7,

        /// <summary>
        /// 回款计划
        /// </summary>
        CRM_RECEIVABLE_PLAN=8,
    }
}
