using Volo.Abp.Application.Dtos;

namespace Umbrella.Directories
{
    public class PagedCurrencyDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
    }
}
