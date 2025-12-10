using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;

namespace Umbrella.Systems
{
    [Serializable]
    [Table("U_OrganizationPost")]
    public class OrganizationPost : FullAuditedAggregateRoot<Guid>
    {
        public OrganizationPost()
        {
        }
        [JsonConstructor]
        public OrganizationPost(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 岗位名称
        /// </summary>
        public string PostName { get; set; }

        /// <summary>
        /// 岗位编码
        /// </summary>
        public string PostCode { get; set; }

        /// <summary>
        /// 岗位排序
        /// </summary>
        public int SortIndex { get; set; }

        /// <summary>
        /// 状态，参见 CommonStatusTypes
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

    }
}
