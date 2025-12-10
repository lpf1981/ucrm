using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Systems
{
    public class MenuRequestDto
    {
        /// <summary>
        /// 菜单名称，模糊匹配
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// 展示状态，参见 CommonStatusEnum 枚举类
        /// </summary>
        public int? Status { get; set; }
        public int? MenuType { get; set; }

        public int? ScopeType { get; set; }
    }
}
