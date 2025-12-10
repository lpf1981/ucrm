/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：地址属性值的实体类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200716
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Directories
* │　类    名：AddressAttributeValue
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Directories
{
    /// <summary>
    /// 地址属性值的实体类
    /// </summary>
    [Serializable]
    [Table("U_AddressAttributeValue")]
    public class AddressAttributeValue : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public AddressAttributeValue()
        {
        }
        [JsonConstructor]
        public AddressAttributeValue(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// 获取或设置地址属性标识符
        /// </summary>
        public Guid AttributeId { get; set; }

        /// <summary>
        /// 关联ID
        /// </summary>
        public Guid AddressId { get; set; }

        /// <summary>
        /// 属性值
        /// </summary>
        [StringLength(256)]
        public string AttributeValue { get; set; }

        /// <summary>
        /// 属性的XML
        /// </summary>
        [StringLength(1024)]
        public string AttributeXml { get; set; }

        /// <summary>
        /// 获取或设置签出属性名称
        /// </summary>
        [StringLength(256)]
        public string Name { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示该值是否已预先选定
        /// </summary>
        public bool IsPreSelected { get; set; }

        /// <summary>
        /// 获取或设置显示顺序
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
