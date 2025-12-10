using System;
using System.Collections.Generic;
using System.Text;

namespace Umbrella.Systems
{
    public class SettingDto
    {
        /// <summary>
        /// 分组
        /// </summary>
        public string Group { get; set; }

        /// <summary>
        /// 分组显示名称
        /// </summary>
        public string GroupDisplayName { get; set; }

        public List<SettingItemDto> SettingItemOutput { get; set; }

        public SettingDto()
        {
            SettingItemOutput = new List<SettingItemDto>();
        }
    }
}
