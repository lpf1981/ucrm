using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Sales
{
    public class PagedBusinessStatusTypeDto : PagedResultRequestDto
    {
        public string? Keyword { get; set; }
        public string? Sorting { get; set; }
    }
}
