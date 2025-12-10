using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Crm.Finances
{
    public class ContractTransferDto
    {
        /// <summary>
        /// 合同编号
        /// </summary>
        public Guid? ContractId { get; set; }

        /// <summary>
        /// 新负责人的用户编号
        /// </summary>
        public Guid? NewOwnerUserId { get; set; }

        /// <summary>
        /// 老负责人加入团队后的权限级别。如果 null 说明移除
        /// </summary>
        public int OldOwnerPermissionLevel { get; set; }
    }
}
