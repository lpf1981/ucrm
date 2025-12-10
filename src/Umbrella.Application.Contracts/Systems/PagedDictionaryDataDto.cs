using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Systems
{
    public class PagedDictionaryDataDto : PagedResultRequestDto
    {
        public string? Label { get; set; }
        public int? Status { get; set; }
        public string? DictType { get; set; }
        public string? Sorting { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
