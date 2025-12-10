using System;
using System.Collections.Generic;
using Umbrella.Enums;

namespace Umbrella
{
    /// <summary>
    /// 条件属性的实体类
    /// </summary>
    public class AttributeCondition
    {
        /// <summary>
        /// id
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 属性控件类型
        /// </summary>
        public AttributeControlTypes AttributeControlType { get; set; }

        /// <summary>
        /// 选中的值
        /// </summary>
        public List<MySelectListItem> Values { get; set; } = new List<MySelectListItem>();

        /// <summary>
        /// 选中的值的ID
        /// </summary>
        public string SelectedValueId { get; set; } = string.Empty;
    }
}
