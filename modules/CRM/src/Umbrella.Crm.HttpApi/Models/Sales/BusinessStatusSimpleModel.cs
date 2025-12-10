using Newtonsoft.Json;
using System;
using System.Text.Json.Serialization;

namespace Umbrella.Crm.Models.Sales
{
    public class BusinessStatusSimpleModel
    {
        /// <summary>
        /// 状态编号
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 状态名
        /// </summary>
        [JsonProperty("name")]
        public string StatusName { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        [JsonProperty("sort")]
        public int SortIndex { get; set; }
    }
}
