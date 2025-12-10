using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Crm.Models.Sales
{
    /// <summary>
    /// 机会选择的实体数据
    /// </summary>
    public class OpportunitySeletedModel
    {
        /// <summary>
        /// 接收人ID
        /// </summary>
        public Guid ReceiverId { get; set; }

        /// <summary>
        /// 接收数据ID
        /// </summary>
        public Guid ReceiveDataId { get; set; }

        /// <summary>
        /// 注释
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// 机会ID列表
        /// </summary>
        public List<Guid> OpportunityId { get; set; }
    }
}
