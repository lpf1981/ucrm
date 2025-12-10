using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Systems
{
    public class CreateDictionaryDataDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 字典编码
        /// </summary>
        [JsonProperty("dictType")]
        public string DictType { get; set; }

        /// <summary>
        /// 显示名
        /// </summary>
        [JsonProperty("label")] 
        public string DisplayText { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        [JsonProperty("sort")]
        public int SortIndex { get; set; }

        /// <summary>
        /// 字典的值
        /// </summary>
        [MaxLength(128)]
        [JsonProperty("value")]
        public string DictionaryValue { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [MaxLength(1024)]
        [JsonProperty("remark")]
        public string? Description { get; set; }

        [MaxLength(128)]
        public string? ColorType { get; set; }

        [MaxLength(254)]
        public string? CssClass { get; set; }

        public Guid? DictionaryTypeId { get; set; }
    }
}
