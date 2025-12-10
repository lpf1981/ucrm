using Newtonsoft.Json;
using System;
using System.Text.Json.Serialization;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Products
{
    public class ProductCategoryDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 分类名称
        /// </summary>
        [JsonProperty("name")]
        public string CategoryName { get; set; }

        /// <summary>
        /// 父级编号
        /// </summary>
        public Guid? ParentId { get; set; }
    }
}
