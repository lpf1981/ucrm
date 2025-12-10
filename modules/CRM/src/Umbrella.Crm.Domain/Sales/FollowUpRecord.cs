/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：跟进记录
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200420
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Sales
* │　类    名：FollowUpRecord
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// FollowUpRecord:销售机会日志实体
    /// </summary>
    [Serializable]
    [Table("C_M_FollowUpRecord")]
    public class FollowUpRecord : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public FollowUpRecord()
        {
        }
        [JsonConstructor]
        public FollowUpRecord(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 对应的销售机会ID
        /// </summary>
        public Guid OpportunityId { get; set; }

        /// <summary>
        /// 记录类型
        /// </summary>
        public int DataType { get; set; }

        /// <summary>
        /// 跟进类型
        /// </summary>
        public int FollowUpType { get; set; }

        /// <summary>
        /// 详情
        /// </summary>
        [StringLength(1000)]
        public string? Details { get; set; } = string.Empty;

        /// <summary>
        /// 关联的商机数组
        /// </summary>
        public string? BusinessesIds { get; set; }

        /// <summary>
        /// 联系人ID
        /// </summary>
        public string? ContactIds { get; set; }

        /// <summary>
        /// 附件地址
        /// </summary>
        [StringLength(1000)]
        public string? Attachments { get; set; }

        /// <summary>
        /// 图片地址
        /// </summary>
        [StringLength(1000)]
        public string? ImageUrls { get; set; }

        /// <summary>
        /// 日志类型
        /// </summary>
        public int LogsType { get; set; }

        /// <summary>
        /// 下次联系时间
        /// </summary>
        public DateTime? ContactNextTime { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 关联的商机
        /// </summary>
        public List<Business> Business { get; set; }
    }
}
