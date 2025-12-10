using System;
using System.Collections.Generic;

namespace Umbrella.Systems;

public class CreateRoleToOrganizationUnitDto
{
    public List<Guid> RoleId { get; set; }
    
    public Guid OrganizationUnitId { get; set; }
}