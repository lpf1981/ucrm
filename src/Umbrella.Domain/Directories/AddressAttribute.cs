/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：地址属性的实体类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200716
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Directories
* │　类    名：AddressAttribute
* └──────────────────────────────────────────────────────────────┘
*/
using AutoMapper.Configuration.Annotations;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Umbrella.Enums;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Directories
{
    /// <summary>
    /// 地址属性的实体类
    /// </summary>
    [Serializable]
    [Table("U_AddressAttribute")]
    public class AddressAttribute : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public AddressAttribute()
        {
        }
        [JsonConstructor]
        public AddressAttribute(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 属性名
        /// </summary>
        [StringLength(256)]
        public string Name { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示该属性是否必须
        /// </summary>
        public bool IsRequired { get; set; }

        /// <summary>
        /// 获取或设置属性控件类型标识符
        /// </summary>
        public int AttributeControlTypeId { get; set; }

        /// <summary>
        /// 获取或设置显示顺序
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// 获取属性控件类型
        /// </summary>
        [Ignore]
        public AttributeControlTypes AttributeControlType
        {
            get => (AttributeControlTypes)AttributeControlTypeId;
            set => AttributeControlTypeId = (int)value;
        }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
