using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Systems
{
    public class PagedOrganizationUnitRoleDto : PagedResultRequestDto
    {
        public Guid OrganizationUnitId { get; set; }

    }
}