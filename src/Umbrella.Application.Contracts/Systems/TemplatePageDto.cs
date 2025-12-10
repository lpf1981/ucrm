using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Systems
{
    public class TemplatePageDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 装修模板编号
        /// </summary>
        public Guid TemplateId { get; set; }
        public int TypeId { get; set; }
        /// <summary>
        /// 页面名称
        /// </summary>
        public string PageName { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string? Remarks { get; set; }

        /// <summary>
        /// 预览图，多个逗号分隔
        /// </summary>
        public List<string>? PreviewPicUrls { get; set; }

        /// <summary>
        /// 页面属性，JSON 格式
        /// </summary>
        public string? Property { get; set; }

        /// <summary>
        /// 租户Id
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
