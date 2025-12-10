using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.System
{
    public class PagedCustomerConfigDto : PagedResultRequestDto
    {
        public int DataType { get; set; }
    }
}
