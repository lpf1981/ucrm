using System.Collections.Generic;

namespace Umbrella.Systems
{
    public class PermissionDto
    {
        public List<string> Grants { get; set; } = new List<string>();

        public List<string> AllGrants { get; set; } = new List<string>();

        public List<PermissionTreeDto> Permissions { get; set; } = new List<PermissionTreeDto>();
    }
}
