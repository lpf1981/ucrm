using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Enums
{
    public enum ExistStatusTypes
    {
        /// <summary>
        /// 重复
        /// </summary>
        Duplicate=2,

        /// <summary>
        /// 不存在
        /// </summary>
        NotExists = 1,

        /// <summary>
        /// 参数错误
        /// </summary>
        ParamError=3,
    }
}
