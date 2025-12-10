using Volo.Abp.Application.Dtos;

namespace Umbrella.Users
{
    public class PagedTenantDto : PagedResultRequestDto
    {
        public string? Name { get; set; }
    }
}
