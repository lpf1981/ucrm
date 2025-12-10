using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Systems
{
    public class PagedDepartmentDto : PagedResultRequestDto
    {
        public string? Name { get; set; }
        public int? Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
