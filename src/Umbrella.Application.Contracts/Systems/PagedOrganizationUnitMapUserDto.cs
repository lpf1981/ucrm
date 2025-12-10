using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Systems
{

    public class PagedOrganizationUnitMapUserDto : PagedResultRequestDto
    {
        public Guid OrganizationUnitId { get; set; }

        public string Filter { get; set; }
    }
}