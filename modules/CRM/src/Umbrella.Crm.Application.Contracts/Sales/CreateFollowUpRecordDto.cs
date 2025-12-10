/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：新建销售机会日志
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200331
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Sales
* │　类    名：CreateFollowUpRecordDto
* └──────────────────────────────────────────────────────────────┘
*/
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 新建销售机会日志
    /// </summary>
    public class CreateFollowUpRecordDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 对应的销售机会ID
        /// </summary>
        [JsonProperty("bizId")]
        public Guid OpportunityId { get; set; }

        /// <summary>
        /// 记录类型
        /// </summary>
        [JsonProperty("bizType")]
        public int DataType { get; set; }

        /// <summary>
        /// 关联的商机数组
        /// </summary>
        public List<string>? BusinessesIds { get; set; }

        public List<string>? Businesses { get; set; }

        public List<string>? ContactIds { get; set; }

        public List<string>? Contact { get; set; }

        /// <summary>
        /// 详情
        /// </summary>
        [MaxLength(1000)]
        [JsonProperty("content")]
        public string Details { get; set; } = string.Empty;

        /// <summary>
        /// 附件地址
        /// </summary>
        [MaxLength(1000)]
        public string Attachments { get; set; } = string.Empty;

        /// <summary>
        /// 图片地址
        /// </summary>
        [MaxLength(1000)]
        public string ImageUrls { get; set; } = string.Empty;

        /// <summary>
        /// 日志类型
        /// </summary>
        public int LogsType { get; set; }

        /// <summary>
        /// 跟进类型
        /// </summary>
        [JsonProperty("followUpType")]
        public int FollowUpType { get; set; }

        /// <summary>
        /// 下次联系时间
        /// </summary>
        [JsonProperty("nextTime")]
        public DateTime? ContactNextTime { get; set; }
    }
}
