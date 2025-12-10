using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Crm.Models.Sales
{
    public class AuditOperateModel
    {
        /// <summary>
        /// 操作ID
        /// </summary>
        public Guid AuditId { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }
    }
}
