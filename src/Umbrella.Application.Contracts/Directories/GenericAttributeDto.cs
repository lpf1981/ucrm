using System;
using System.Collections.Generic;
using Umbrella.Enums;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Directories
{
    public class GenericAttributeDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// key值
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// value值
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// 获取或设置文本提示
        /// </summary>
        public string TextPrompt { get; set; }

        /// <summary>
        /// 实体ID
        /// </summary>
        public Guid EntityId { get; set; }

        /// <summary>
        /// 是否是必须的
        /// </summary>
        public bool IsRequired { get; set; }

        /// <summary>
        /// 是否需要可发布的产品才能显示此属性
        /// </summary>
        public bool ShippableProductRequired { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示属性是否标记为免税
        /// </summary>
        public bool IsTaxExempt { get; set; }

        /// <summary>
        /// 获取或设置税务类别标识符
        /// </summary>
        public Guid TaxCategoryId { get; set; }

        /// <summary>
        /// 获取或设置属性控件类型标识符
        /// </summary>
        public int AttributeControlType { get; set; }

        /// <summary>
        /// 组的数据
        /// </summary>
        public string KeyGroup { get; set; }

        /// <summary>
        /// 控件类型
        /// </summary>
        public AttributeControlTypes AttributeControl { get; set; }

        /// <summary>
        /// 获取或设置显示顺序
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示实体是否限制/限制到某些存储区
        /// </summary>
        public bool LimitedToStores { get; set; }

        /// <summary>
        /// 获取或设置最小长度的验证规则（用于textbox和多行textbox）
        /// </summary>
        public int? ValidationMinLength { get; set; }

        /// <summary>
        /// 获取或设置最大长度的验证规则（用于textbox和多行textbox）
        /// </summary>
        public int? ValidationMaxLength { get; set; }

        /// <summary>
        /// 获取或设置允许的文件扩展名的验证规则（用于文件上载）
        /// </summary>
        public string ValidationFileAllowedExtensions { get; set; }

        /// <summary>
        /// 获取或设置文件最大大小（以KB为单位）的验证规则（用于文件上载）
        /// </summary>
        public int? ValidationFileMaximumSize { get; set; }

        /// <summary>
        /// 获取或设置默认值（用于textbox和多行textbox）
        /// </summary>
        public string DefaultValue { get; set; }

        /// <summary>
        /// 获取或设置应启用（可见）此属性的条件（取决于其他属性）。
        /// </summary>
        public string ConditionAttributeXml { get; set; }

        /// <summary>
        /// 启用条件过滤
        /// </summary>
        public bool EnableCondition { get; set; }

        /// <summary>
        /// 条件属性
        /// </summary>
        public List<AttributeCondition> ConditionAttributes { get; set; }

        /// <summary>
        /// 条件属性
        /// </summary>
        public List<GenericAttributeValueDto> GenericAttributeValues { get; set; }

        /// <summary>
        /// 关联的店铺ID
        /// </summary>
        public Guid StoreId { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
