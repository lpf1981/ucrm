using System;
using System.Collections.Generic;
using System.Text;

namespace Umbrella.Systems
{
    public class UpdateSettingDto
    {
        public Dictionary<string, string> Values { get; set; }

        public UpdateSettingDto()
        {
            Values = new Dictionary<string, string>();
        }
    }
}
