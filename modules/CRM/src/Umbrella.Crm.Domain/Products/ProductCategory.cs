using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Products
{
    [Serializable]
    [Table("C_M_ProductCategory")]
    public class ProductCategory : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public ProductCategory()
        {
        }
        [JsonConstructor]
        public ProductCategory(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 分类名称
        /// </summary>
        public string CategoryName { get; set; }

        /// <summary>
        /// 分类编码
        /// </summary>
        public string CategoryCode { get; set; }

        /// <summary>
        /// 父级编号
        /// </summary>
        public Guid? ParentId { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
