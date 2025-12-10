using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Sales
{
    public class PagedBusinessDto : PagedResultRequestDto
    {
        public int? SceneType { get; set; }
        public string Name { get; set; }
        public Guid? UserId { get; set; }
        public Guid? CustomerId { get; set; }
    }
}
