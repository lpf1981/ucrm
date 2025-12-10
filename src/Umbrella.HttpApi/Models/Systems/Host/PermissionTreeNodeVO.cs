using System.Collections.Generic;

namespace Umbrella.Models.Systems.Host
{
    public class PermissionTreeNodeVO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public string GroupName { get; set; }

        public string ParentId { get; set; }
        public int Status { get; set; }
        public int Scope { get; set; }

        public List<PermissionTreeNodeVO> Children { get; set; } = new();

    }
}
