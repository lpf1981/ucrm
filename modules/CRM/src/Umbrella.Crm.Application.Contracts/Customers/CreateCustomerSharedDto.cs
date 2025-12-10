/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：客户共享的实体映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200530
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：CreateCustomerSharedDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 客户共享的实体映射
    /// </summary>
    public class CreateCustomerSharedDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid CustomersId { get; set; }

        /// <summary>
        /// 共享用户ID
        /// </summary>
        public Guid ShareUserId { get; set; }
    }
}
