using System;
using System.Collections.Generic;
using System.Text;

namespace Umbrella.Systems
{
    public class TreeDto
    {
        public string Title { get; set; }

        public Guid Key { get; set; }

        public List<TreeDto> Children { get; set; }
    }
}
