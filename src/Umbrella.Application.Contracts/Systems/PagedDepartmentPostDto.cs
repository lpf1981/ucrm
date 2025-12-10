using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Systems
{
    public class PagedDepartmentPostDto : PagedResultRequestDto
    {
        public string? Code { get; set; }

        public string? Name { get; set; }

        public int? Status { get; set; }

        public string? Sorting { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }
    }
}
