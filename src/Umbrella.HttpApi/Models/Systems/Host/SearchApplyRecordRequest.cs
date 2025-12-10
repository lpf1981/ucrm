using System;

namespace Umbrella.Models.Systems.Host
{
    public class SearchApplyRecordRequest : SearchRequestBase
    {
        /// <summary>
        /// 申请人
        /// </summary>
        public string? Applayer { get; set; }
        /// <summary>
        /// 公司名
        /// </summary>
        public string? CompanyName { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime[]? CreateTime { get; set; }
        /// <summary>
        /// 申请人电话
        /// </summary>
        public string? Mobile { get; set; }
    }
}
