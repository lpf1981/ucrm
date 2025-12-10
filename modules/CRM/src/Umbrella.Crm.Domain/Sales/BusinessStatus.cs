using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// BusinessStatus:商机状态实体类.
    /// </summary>
    [Serializable]
    [Table("C_M_BusinessStatus")]
    public class BusinessStatus : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public BusinessStatus()
        {
        }
        [JsonConstructor]
        public BusinessStatus(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 状态类型编号
        /// </summary>
        public Guid TypeId { get; set; }

        /// <summary>
        /// 状态名
        /// </summary>
        public string StatusName { get; set; }

        /// <summary>
        /// 赢单率，百分比
        public int? Percent { get; set; }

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
