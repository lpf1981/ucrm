/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：客户共享信息实体类的映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200530
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：CustomerSharedDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 客户共享信息实体类的映射
    /// </summary>
    public class CustomerSharedDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 客户ID
        /// </summary>
        public Guid CustomersId { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 共享用户ID
        /// </summary>
        public Guid ShareUserId { get; set; }
    }
}
