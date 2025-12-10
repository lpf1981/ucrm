using System;

namespace Umbrella.Models.Systems.Host
{
    public class OrganizationPostSimpleDto
    {
        /// <summary>
        /// 岗位序号
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 岗位名称
        /// </summary>
        public string Name { get; set; }
    }
}
