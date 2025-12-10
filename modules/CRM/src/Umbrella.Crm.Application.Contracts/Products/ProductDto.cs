using Newtonsoft.Json;
using System;
using System.Text.Json.Serialization;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Products
{
    public class ProductDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 产品名称
        /// </summary>
        [JsonProperty("name")]
        public string ProductName { get; set; }

        /// <summary>
        ///产品编码
        /// </summary>
        [JsonProperty("no")]
        public string ProductNo { get; set; }


        /// <summary>
        /// 单位
        /// </summary>
        public int Unit { get; set; }

        /// <summary>
        /// 价格
        /// </summary>
        public int Price { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 产品分类编号
        /// </summary>
        public Guid CategoryId { get; set; }

        /// <summary>
        /// 产品描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 负责人的用户编号
        /// </summary>
        public Guid OwnerUserId { get; set; }
    }
}
