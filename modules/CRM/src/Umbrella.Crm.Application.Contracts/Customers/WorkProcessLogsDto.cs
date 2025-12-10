

using System;
using Volo.Abp.Application.Dtos;
/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：工作流程记录的实体映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20220922
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：WorkProcessLogsDto
* └──────────────────────────────────────────────────────────────┘
*/
namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// TasksDto:工作流程记录的实体映射.
    /// </summary>
    public class WorkProcessLogsDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 租户id
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 处理人ID
        /// </summary>
        public Guid HandlerId { get; set; }
    }
}
