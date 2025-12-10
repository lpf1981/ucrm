using System;

namespace Umbrella.Models.Systems.Host
{
    public class SearchAuditLogRequest : SearchRequestBase
    {
        /// <summary>
        /// 类型
        /// </summary>
        public string? Type { get; set; }
        /// <summary>
        /// 子类型
        /// </summary>
        public string? SubType { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime[]? CreateTime { get; set; }
        /// <summary>
        /// 操作类型
        /// </summary>
        public string? Action { get; set; }
        /// <summary>
        /// 业务ID
        /// </summary>
        public string? BizId { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid? UserId { get; set; }
    }
}
