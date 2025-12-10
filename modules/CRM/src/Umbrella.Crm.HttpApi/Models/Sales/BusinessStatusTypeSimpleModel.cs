using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Umbrella.Crm.Models.Sales
{
    public class BusinessStatusTypeSimpleModel
    {
        /// <summary>
        /// 状态编号
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 状态名
        /// </summary>
        [JsonProperty("name")]
        public string TypeName { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        [JsonProperty("sort")]
        public int SortIndex { get; set; }
    }
}
