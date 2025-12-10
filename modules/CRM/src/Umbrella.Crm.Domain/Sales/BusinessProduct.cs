using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// BusinessProduct:商机产品关联表实体类.
    /// </summary>
    [Serializable]
    [Table("C_M_BusinessProduct")]
    public class BusinessProduct : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public BusinessProduct()
        {
        }
        [JsonConstructor]
        public BusinessProduct(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 商机编号
        /// </summary>
        public Guid BusinessId { get; set; }

        /// <summary>
        /// 产品编号
        /// </summary>
        public Guid ProductId { get; set; }

        /// <summary>
        /// 产品单价，单位：元
        /// </summary>
        public int ProductPrice { get; set; }

        /// <summary>
        /// 商机价格, 单位：元
        /// </summary>
        public int BusinessPrice { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 总计价格，单位：元
        /// </summary>
        public int TotalPrice { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
