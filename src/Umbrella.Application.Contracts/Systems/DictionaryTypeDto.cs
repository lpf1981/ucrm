using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Systems
{
    public class DictionaryTypeDto : EntityDto<Guid>
    {
        /// <summary>
        /// 字典类型名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 字典类型
        /// </summary>
        [JsonProperty("type")]
        public string DictType { get; set; }

        /// <summary>
        /// 状态，参见 CommonStatusEnum 枚举类
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [JsonProperty("remark")]
        public string Remarks { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// 关联的字典数据
        /// </summary>
        public List<DictionaryDataDto>? DictData { get; set; }
    }
}
