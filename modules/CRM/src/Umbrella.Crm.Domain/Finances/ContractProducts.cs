/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：合同的实体类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200340
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Finances
* │　类    名：ContractProudcts
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Finances
{
    /// <summary>
    /// ContractProducts:合同产品实体类.
    /// </summary>
    [Serializable]
    [Table("C_M_ContractProducts")]
    public class ContractProducts : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public ContractProducts()
        {
        }
        [JsonConstructor]
        public ContractProducts(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 合同ID
        /// </summary>
        public Guid ContractId { get; set; }

        /// <summary>
        /// 产品id
        /// </summary>
        public Guid? ProductId { get; set; }

        public int? TotalPrice { get; set; }

        /// <summary>
        /// 产品名
        /// </summary>
        [StringLength(254)]
        public string ProductName { get; set; }
    }
}
