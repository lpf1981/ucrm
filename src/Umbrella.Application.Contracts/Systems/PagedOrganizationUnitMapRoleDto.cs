using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Systems
{
    public class PagedOrganizationUnitMapRoleDto : PagedResultRequestDto
    {
        public Guid OrganizationUnitId { get; set; }

        public string Filter { get; set; }
    }
}