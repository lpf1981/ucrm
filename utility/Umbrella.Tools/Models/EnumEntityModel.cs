using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Tools.Models
{
    public class EnumEntityModel
    {
        /// <summary>
        /// 枚举的描述
        /// </summary>
        public string Description { set; get; }

        /// <summary>
        /// 枚举名称
        /// </summary>
        public string Title { set; get; }

        /// <summary>
        /// 枚举对象的值
        /// </summary>
        public int Value { set; get; }
    }
}
