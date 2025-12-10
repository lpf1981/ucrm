using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Products
{
    public class PagedProductDto : PagedResultRequestDto
    {
        /// <summary>
        /// 产品名称
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int? Status { get; set; }
    }
}
