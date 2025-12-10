using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Sales
{
    public class OpportunitiesTransferLogDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 转移的数据ID
        /// </summary>
        public Guid DataId { get; set; }

        /// <summary>
        /// 数据类型
        /// </summary>
        public int DataType { get; set; }

        /// <summary>
        /// 转移时间
        /// </summary>
        public DateTime TransferTime { get; set; }

        /// <summary>
        /// 转移的用户ID
        /// </summary>
        public Guid ToTransferUserId { get; set; }

        /// <summary>
        /// 原用户ID
        /// </summary>
        public Guid FromTransferUserId { get; set; }

        /// <summary>
        /// 原因
        /// </summary>
        public string? Reason { get; set; }

        public Guid? TenantId { get; set; }
    }
}
