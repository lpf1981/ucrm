using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Models.Directories
{
    public class AreaNodeVO
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public List<AreaNodeVO> Children { get; set; }
    }
}
