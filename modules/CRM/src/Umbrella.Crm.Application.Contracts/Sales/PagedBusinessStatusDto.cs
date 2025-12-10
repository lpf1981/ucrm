using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Sales
{
    public class PagedBusinessStatusDto : PagedResultRequestDto
    {
        public string? Keyword { get; set; }

        public string? Sorting { get; set; }
    }
}
