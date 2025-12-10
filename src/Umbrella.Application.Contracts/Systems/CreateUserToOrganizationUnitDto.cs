using System;
using System.Collections.Generic;

namespace Umbrella.Systems
{
    public class CreateUserToOrganizationUnitDto
    {
        public List<Guid> UserId { get; set; }

        public Guid OrganizationUnitId { get; set; }
    }
}