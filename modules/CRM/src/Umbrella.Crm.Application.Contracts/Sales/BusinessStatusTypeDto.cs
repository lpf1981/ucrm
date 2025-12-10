using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Sales
{
    public class BusinessStatusTypeDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 状态类型名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 赢单率
        /// </summary>
        public int Percent { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int SortIndex { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
