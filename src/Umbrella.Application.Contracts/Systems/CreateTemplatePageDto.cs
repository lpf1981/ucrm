using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Systems
{
    public class CreateTemplatePageDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 装修模板编号
        /// </summary>
        public Guid TemplateId { get; set; }

        /// <summary>
        /// 类型id
        /// </summary>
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

    }
}
