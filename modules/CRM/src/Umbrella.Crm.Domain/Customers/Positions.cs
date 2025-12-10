/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：职位
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200407
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：Position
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
    /// Position:职位实体类.
    /// </summary>
    [Serializable]
    [Table("C_M_Positions")]
    public class Positions : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Positions()
        {
        }
        [JsonConstructor]
        public Positions(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 是否登录
        /// </summary>
        public bool NeedLogin { get; set; }

        /// <summary>
        /// 缩略图
        /// </summary>
        [StringLength(200)]
        public string Thumbnail { get; set; } = string.Empty;

        /// <summary>
        /// 职位名
        /// </summary>
        [StringLength(50)]
        public string PositionName { get; set; } = string.Empty;

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [StringLength(500)]
        public string Remarks { get; set; } = string.Empty;
    }
}
