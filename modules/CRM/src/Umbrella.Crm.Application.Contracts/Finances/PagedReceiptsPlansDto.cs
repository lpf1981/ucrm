using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Finances
{
    public class PagedReceiptsPlansDto : PagedResultRequestDto
    {
        public Guid? CustomerId { get; set; }
        public string? ContractNo { get; set; }

        public Guid? ContractId { get; set; }
        public int? RemindType { get; set; }
    }
}
