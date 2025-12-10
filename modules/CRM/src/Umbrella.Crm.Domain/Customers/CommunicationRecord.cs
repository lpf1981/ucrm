/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：通讯记录的实体类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200331
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：CommunicationRecord
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// CommunicationRecord:通讯记录实体类.
    /// </summary>
    [Serializable]
    [Table("C_M_CommunicationRecord")]
    public class CommunicationRecord : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public CommunicationRecord()
        {
        }
        [JsonConstructor]
        public CommunicationRecord(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 备注
        /// </summary>
        [StringLength(1000)]
        public string Remarks { get; set; } = string.Empty;

        /// <summary>
        /// 地点
        /// </summary>
        [StringLength(200)]
        public string Place { get; set; } = string.Empty;

        /// <summary>
        /// 概要
        /// </summary>
        [StringLength(200)]
        public string Profile { get; set; } = string.Empty;

        /// <summary>
        /// 公司ID
        /// </summary>
        public Guid CompanyID { get; set; }

        /// <summary>
        /// 客户编号
        /// </summary>
        [StringLength(64)]
        public string CustomerNumber { get; set; } = string.Empty;

        /// <summary>
        /// 通话时间
        /// </summary>
        public DateTime? CallTime { get; set; }

        /// <summary>
        /// 详情
        /// </summary>
        [StringLength(4000)]
        public string Details { get; set; } = string.Empty;

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
