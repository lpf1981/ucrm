using Newtonsoft.Json;
using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Systems
{
    public class OrganizationPostDto : EntityDto<Guid>
    {
        /// <summary>
        /// 岗位名称
        /// </summary>
        [JsonProperty("name")]
        public string PostName { get; set; }

        /// <summary>
        /// 岗位编码
        /// </summary>
        public string PostCode { get; set; }

        /// <summary>
        /// 岗位排序
        /// </summary>
        [JsonProperty("sort")]
        public int SortIndex { get; set; }

        /// <summary>
        /// 状态，参见 CommonStatusTypes
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        public string CreationTime { get; set; }
    }
}
