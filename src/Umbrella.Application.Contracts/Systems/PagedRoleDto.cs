using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Systems
{
    public class PagedRoleDto : PagedResultRequestDto
    {
        public string? Filter { get; set; }
    }
}
