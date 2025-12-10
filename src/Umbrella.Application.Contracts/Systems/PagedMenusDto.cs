using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Systems
{
    public class PagedMenusDto : PagedResultRequestDto
    {
        public string Name { get; set; }
        public int? MenuType { get; set; }
        public int? MenuScopeType { get; set; }
        public int? Status { get; set; }
        public string Sorting { get; set; }
    }
}
