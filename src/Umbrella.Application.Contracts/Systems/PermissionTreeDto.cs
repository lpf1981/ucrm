using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Systems
{
    public class PermissionTreeDto
    {
        public string Title { get; set; }

        public string Key { get; set; }

        public List<PermissionTreeDto> Children { get; set; } = new List<PermissionTreeDto>();
    }
}
