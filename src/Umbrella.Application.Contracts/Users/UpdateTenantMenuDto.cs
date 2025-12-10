using System;
using System.Collections.Generic;
using System.Text;

namespace Umbrella.Users
{
    public class UpdateTenantMenuDto
    {
        public Guid TenantId { get; set; }

        public List<Guid> MenuIds { get; set; }
    }
}
