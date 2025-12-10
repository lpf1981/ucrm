/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：共享客户的实体类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200422
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：CustomerShared
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 共享客户的实体类
    /// </summary>
    [Serializable]
    [Table("C_M_CustomerShared")]
    public class CustomerShared : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public CustomerShared()
        {
        }
        [JsonConstructor]
        public CustomerShared(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 用户ID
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
