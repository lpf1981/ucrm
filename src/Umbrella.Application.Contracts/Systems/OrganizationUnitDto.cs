using Newtonsoft.Json;
using System;
using System.Text.Json.Serialization;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Systems
{
    public class OrganizationUnitDto: ExtensibleEntityDto<Guid>
    {
        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 编号
        /// </summary>
        [JsonProperty("orgCode")]
        public string Code { get; set; }

        /// <summary>
        /// 显示名称
        /// </summary>
        [JsonProperty("name")]
        public string DisplayName { get; set; }

        /// <summary>
        /// 父ID
        /// </summary>
        public Guid? ParentId { get; set; }

        /// <summary>
        /// 负责人
        /// </summary>
        public Guid? LeaderUserId { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int? Status { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        public string Phone { get; set; }

        [JsonProperty("sort")]
        public int SortIndex { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }

        public DateTime? CreationTime { get; set;}
    }
}
