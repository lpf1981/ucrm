using Newtonsoft.Json;
using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Products
{
    public class CreateProductCategoryDto : CreationAuditedEntityDto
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
