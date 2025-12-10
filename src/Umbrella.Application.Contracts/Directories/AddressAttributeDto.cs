using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Umbrella.Enums;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Directories
{
    public class AddressAttributeDto : FullAuditedEntityDto<Guid>
    {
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
