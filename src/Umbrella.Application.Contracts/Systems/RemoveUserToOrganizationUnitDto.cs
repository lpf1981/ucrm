using System;

namespace Umbrella.Systems
{
    public class RemoveUserToOrganizationUnitDto
    {
        public Guid UserId { get; set; }

        public Guid OrganizationUnitId { get; set; }
    }
}