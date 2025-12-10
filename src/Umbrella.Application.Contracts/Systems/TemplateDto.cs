using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Systems
{
    public class TemplateDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 模板名称
        /// </summary>
        [JsonProperty("name")]
        public string TemplateName { get; set; }

        /// <summary>
        /// 模版类型ID，对应SystemTypes
        /// </summary>
        public int TypeId { get; set; }

        /// <summary>
        /// 是否使用
        /// </summary>
        public bool Used { get; set; }

        /// <summary>
        /// 使用时间
        /// </summary>
        public DateTime UsedTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// 预览图
        /// </summary>
        /// <param name=""></param>
        public List<string>? PreviewPicUrls { get; set; }

        /// <summary>
        /// uni-app 底部导航属性，JSON 格式
        /// </summary>
        public string? Property { get; set; }

        /// <summary>
        /// 租户Id
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
