using System;
using System.Collections.Generic;

namespace Umbrella.Crm.Customers
{
    public class ContactBusinessVo
    {
        /// <summary>
        /// 联系人编号
        /// </summary>
        public Guid ContactId { get; set; }

        /// <summary>
        /// 商机编号数组
        /// </summary>
        public List<Guid> BusinessIds { get; set; }
    }
}
