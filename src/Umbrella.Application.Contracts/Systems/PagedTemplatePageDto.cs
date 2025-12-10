using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Systems
{
    public class PagedTemplatePageDto : PagedResultRequestDto
    {
        public int TypeId { get; set; }
        public string PageName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Sorting { get; set; }
    }
}
