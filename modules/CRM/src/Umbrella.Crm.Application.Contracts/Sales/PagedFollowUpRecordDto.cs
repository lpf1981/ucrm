using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Sales
{
    public class PagedFollowUpRecordDto : PagedResultRequestDto
    {
        public int? BizType { get; set; }

        public Guid? BizId { get; set; }

        public string? Sorting { get; set; }
    }
}
