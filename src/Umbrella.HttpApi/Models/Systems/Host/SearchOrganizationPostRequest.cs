using System;

namespace Umbrella.Models.Systems.Host
{
    public class SearchOrganizationPostRequest : SearchRequestBase
    {
        /// <summary>
        /// 岗位编码
        /// </summary>
        public string? Code { get; set; }

        /// <summary>
        /// 岗位名称
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// 展示状态
        /// </summary>
        public int? Status { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        public DateTime[]? CreateTime { get; set; }
    }
}
