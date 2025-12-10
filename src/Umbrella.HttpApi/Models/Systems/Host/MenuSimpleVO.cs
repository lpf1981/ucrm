using System;

namespace Umbrella.Models.Systems.Host
{
    public class MenuSimpleVO
    {
        /// <summary>
        /// 菜单编号
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 菜单名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 父菜单 ID
        /// </summary>
        public Guid? ParentId { get; set; }

        /// <summary>
        /// "类型，参见 MenuTypes 枚举类
        /// </summary>
        public int Type { get; set; }
    }
}
