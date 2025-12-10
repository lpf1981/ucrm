using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Directories
{
    public class GenericAttributeValueDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 获取或设置签出属性映射标识符
        /// </summary>
        public Guid AttributeId { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        [StringLength(256)]
        public string Name { get; set; }

        /// <summary>
        /// 获取或设置颜色RGB值（与“color squares”属性类型一起使用）
        /// </summary>
        [StringLength(640)]
        public string ColorSquaresRgb { get; set; }

        /// <summary>
        /// 获取或设置价格调整
        /// </summary>
        public int PriceAdjustment { get; set; }

        /// <summary>
        /// 获取或设置权重调整
        /// </summary>
        public int WeightAdjustment { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示该值是否已预先选定
        /// </summary>
        public bool IsPreSelected { get; set; }

        /// <summary>
        /// 显示顺序
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
