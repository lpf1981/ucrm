using Newtonsoft.Json;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Systems
{
    public class CreateDictionaryTypeDto : CreationAuditedEntityDto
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
    }
}
