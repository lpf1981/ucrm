using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Umbrella.Crm.Products
{
    /// <summary>
    /// Product:产品.
    /// </summary>
    [Serializable]
    [Table("C_M_Product")]
    public class Product : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Product()
        {
        }
        [JsonConstructor]
        public Product(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 产品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        ///产品编码
        /// </summary>
        public string ProductNo { get; set; }


        /// <summary>
        /// 单位
        /// </summary>
        public int Unit { get; set; }

        /// <summary>
        /// 价格
        /// </summary>
        public int Price { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 产品分类编号
        /// </summary>
        public Guid CategoryId { get; set; }

        /// <summary>
        /// 产品描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 负责人的用户编号
        /// </summary>
        public Guid OwnerUserId { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
