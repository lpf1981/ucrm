using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Finances
{
    public class PagedReceiptsRecordDto : PagedResultRequestDto
    {
        public string? Keyword { get; set; }
        public Guid? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? ContractNo { get; set; }
        public Guid? ContractId { get; set; }
        public int? RemindType { get; set; }
        public int? ContractType { get; set; }
        public int? State { get; set; }
        public int? MinAmount { get; set; }
        public int? MaxAmount { get; set; }
    }
}
