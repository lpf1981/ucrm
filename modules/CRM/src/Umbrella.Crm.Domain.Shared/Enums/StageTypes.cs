using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Crm.Enums
{
    public enum StageTypes
    {
        /// <summary>
        /// 有意向
        /// </summary>
        Intention = 1,
        /// <summary>
        /// 洽谈中
        /// </summary>
        Communicate,
        /// <summary>
        /// 合同确定中
        /// </summary>
        InContract,
        /// <summary>
        /// 合同签订
        /// </summary>
        Contract,
        /// <summary>
        /// 服务中
        /// </summary>
        Service,
        /// <summary>
        /// 重约
        /// </summary>
        Again

    }
}
