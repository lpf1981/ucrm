using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Users
{
    public class PagedApplyRecordDto : PagedResultRequestDto
    {
        public string Applyer { get; set; }
        public string ApplyMobile { get; set; }
        public string CompanyName { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
