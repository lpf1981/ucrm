using System;

namespace Umbrella.Models.Systems.Host
{
    public class PagedMenusVO : SearchRequestBase
    {
        /// <summary>
        /// 菜单名称，模糊匹配
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// 展示状态，参见 CommonStatusEnum 枚举类
        /// </summary>
        public int? Status { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public int? ScopeType { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        public DateTime[]? CreateTime { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public string? Sorting { get; set; }
    }
}
