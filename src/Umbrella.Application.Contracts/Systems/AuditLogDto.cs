using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Systems
{
    public class AuditLogDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 程序名
        /// </summary>
        public string ApplicationName { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid? UserId { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>

        public Guid? TenantId { get; set; }

        public string TenantName { get; set; }

        public Guid? ImpersonatorUserId { get; set; }

        public Guid? ImpersonatorTenantId { get; set; }

        public string ExecutionTime { get; set; }

        public int ExecutionDuration { get; set; }

        public string ClientIpAddress { get; set; }

        public string ClientName { get; set; }

        public string ClientId { get; set; }

        public string CorrelationId { get; set; }

        public string BrowserInfo { get; set; }

        public string HttpMethod { get; set; }

        public string Url { get; set; }

        public string Exceptions { get; set; }

        public string Comments { get; set; }

        public int? HttpStatusCode { get; set; }

        public List<PagedEntityChangeDto> EntityChanges { get; set; }

        public List<AuditLogActionDto> Actions { get; set; }
    }
}