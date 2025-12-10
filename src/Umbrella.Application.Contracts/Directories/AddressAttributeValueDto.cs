using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Directories
{
    public class AddressAttributeValueDto : FullAuditedEntityDto<Guid>
    {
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
