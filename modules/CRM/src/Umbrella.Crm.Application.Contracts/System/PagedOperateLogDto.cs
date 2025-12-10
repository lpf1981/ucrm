using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.System
{
    public class PagedOperateLogDto : PagedResultRequestDto
    {
        public int? DataIType { get; set; }
        public Guid? DataId { get; set; }
    }
}
