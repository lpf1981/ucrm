using System;
using System.Collections.Generic;

namespace Umbrella.Crm.Customers
{
    public class ContactBusinessVo2
    {
        /// <summary>
        /// 商机编号
        /// </summary>
        public Guid BusinessId { get; set; }

        /// <summary>
        /// 联系人编号数组
        /// </summary>
        public List<Guid> ContactIds { get; set; }
    }
}
