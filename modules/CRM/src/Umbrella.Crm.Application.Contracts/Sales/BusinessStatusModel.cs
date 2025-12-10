using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Umbrella.Crm.Sales
{
    public class BusinessStatusModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        [JsonProperty("id")]
        public Guid TypeId { get; set; }

        /// <summary>
        /// 状态类型名
        /// </summary>
        [JsonProperty("name")]
        public string TypeName { get; set; }

        /// <summary>
        /// 使用的部门编号
        /// </summary>
        public List<Guid> DeptIds { get; set; }

        /// <summary>
        /// 商机状态集合
        /// </summary>
        public List<BusinessStatusDto> Statuses { get; set; }
    }
}
