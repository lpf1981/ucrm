using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Sales
{
    public class BusinessStatusDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 状态类型编号
        /// </summary>
        public Guid? TypeId { get; set; }

        /// <summary>
        /// 状态名
        /// </summary>
        [JsonProperty("name")]
        public string StatusName { get; set; }

        /// <summary>
        /// 赢单率，百分比
        /// </summary>
        public int Percent { get; set; }

        public List<Guid>? DeptIds { get; set; }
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
