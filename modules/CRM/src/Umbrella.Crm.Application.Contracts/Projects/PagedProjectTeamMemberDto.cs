using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Projects
{
    public class PagedProjectTeamMemberDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
    }
}
