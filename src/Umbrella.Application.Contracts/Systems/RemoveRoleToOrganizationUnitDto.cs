using System;

namespace Umbrella.Systems
{
    public class RemoveRoleToOrganizationUnitDto
    {
        public Guid RoleId { get; set; }

        public Guid OrganizationUnitId { get; set; }
    }
}