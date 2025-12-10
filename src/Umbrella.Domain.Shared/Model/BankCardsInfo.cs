using System;
using System.Collections.Generic;
using System.Text;

namespace Umbrella.Model
{
    public class BankCardsInfo
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 类型
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 类型名
        /// </summary>
        public string TypeName { get; set; } = string.Empty;

        /// <summary>
        /// 编号
        /// </summary>
        public string BankCode { get; set; } = string.Empty;
    }
}
