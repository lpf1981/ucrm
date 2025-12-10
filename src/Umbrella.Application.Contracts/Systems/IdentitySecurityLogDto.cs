using System;

namespace Umbrella.Systems
{
    public class IdentitySecurityLogDto
    {
        /// <summary>
        /// 数据ID
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 程序名
        /// </summary>
        public string ApplicationName { get; set; }

        /// <summary>
        /// 信息标记
        /// </summary>
        public string Identity { get; set; }

        /// <summary>
        /// 操作名
        /// </summary>
        public string Action { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid? UserId { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 租户名
        /// </summary>
        public string TenantName { get; set; }

        /// <summary>
        /// 客户端ID
        /// </summary>
        public string ClientId { get; set; }

        /// <summary>
        /// 响应ID
        /// </summary>
        public string CorrelationId { get; set; }

        /// <summary>
        /// 客户Ip地址
        /// </summary>
        public string ClientIpAddress { get; set; }

        /// <summary>
        /// 浏览器信息
        /// </summary>
        public string BrowserInfo { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreationTime { get; set; }
    }
}
