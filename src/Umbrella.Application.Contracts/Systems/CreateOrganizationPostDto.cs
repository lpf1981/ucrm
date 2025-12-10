using Newtonsoft.Json;
using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Systems
{
    public class CreateOrganizationPostDto : CreationAuditedEntityDto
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
        /// 邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 状态，参见 CommonStatusTypes
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// 负责人
        /// </summary>
        public Guid? LeaderUserId { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

    }
}
