using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Systems
{
    public class PagedTemplateDto : PagedResultRequestDto
    {
        public int TypeId { get; set; }
        public string? TemplateName { get; set; }
        public bool? Used { get; set; }
        public DateTime? UsedStartTime { get; set; }
        public DateTime? UsedEndTime { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Sorting { get; set; }
    }
}
