/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：销售机会
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200331
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Sales
* │　类    名：SalesOpportunitiesDto
* └──────────────────────────────────────────────────────────────┘
*/
using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 销售机会
    /// </summary>
    public class SalesOpportunitiesDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 机会名称
        /// </summary>
        [JsonProperty("name")]
        public string OpportunitiesName { get; set; }

        /// <summary>
        /// 成功几率
        /// </summary>
        public int? Probability { get; set; }

        /// <summary>
        /// 预计金额
        /// </summary>
        public int? ExpectedAmount { get; set; }

        /// <summary>
        /// 关联的公司ID
        /// </summary>
        public string? CompanyName { get; set; }

        /// <summary>
        /// 销售编号
        /// </summary>
        [MaxLength(64)]
        public string? SaleNumber { get; set; }

        /// <summary>
        /// 等级
        /// </summary>
        [JsonProperty("level")]
        public int Grade { get; set; }

        /// <summary>
        /// 阶段
        /// </summary>
        public int Stage { get; set; }

        /// <summary>
        /// 机会来源
        /// </summary>
        [JsonProperty("source")]
        public int? SaleSource { get; set; }

        /// <summary>
        /// 机会类型
        /// </summary>
        public int? SaleType { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [MaxLength(500)]
        public string? Remarks { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 客户ID
        /// </summary>
        public Guid CustomerId { get; set; }

        /// <summary>
        /// 客户名
        /// </summary>
        [MaxLength(50)]
        public string CustomerName { get; set; } = string.Empty;

        /// <summary>
        /// 联系电话
        /// </summary>
        [MaxLength(20)]
        public string Telephone { get; set; } = string.Empty;

        /// <summary>
        /// 联系人
        /// </summary>
        [MaxLength(50)]
        public string Contacts { get; set; } = string.Empty;

        /// <summary>
        /// 手机号
        /// </summary>
        [MaxLength(32)]
        public string Mobile { get; set; } = string.Empty;

        /// <summary>
        /// QQ
        /// </summary>
        [StringLength(32)]
        public string QQ { get; set; } = string.Empty;

        /// <summary>
        /// 微信
        /// </summary>
        [MaxLength(100)]
        public string Wechat { get; set; } = string.Empty;

        /// <summary>
        /// 邮箱
        /// </summary>
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// 所在地
        /// </summary>
        public Guid AreaId { get; set; }

        /// <summary>
        /// 详细地址
        /// </summary>
        [MaxLength(1000)]
        public string DetailAddress { get; set; } = string.Empty;

        /// <summary>
        /// 所属行业
        /// </summary>
        [JsonProperty("industryId")]
        public int? Industry { get; set; }

        /// <summary>
        /// 负责人
        /// </summary>
        public Guid OwnerUserId { get; set; }

        /// <summary>
        /// 转化状态,true 表示已转换
        /// </summary>
        public bool TransformStatus { get; set; }

        /// <summary>
        /// 跟进状态
        /// </summary>
        public bool FollowUpStatus { get; set; }

        /// <summary>
        /// 最后跟进时间
        /// </summary>
        public DateTime? ContactLastTime { get; set; }

        /// <summary>
        /// 最后跟进内容
        /// </summary>
        [MaxLength(4000)]
        public string? ContactLastContent { get; set; } = string.Empty;

        /// <summary>
        /// 下次联系时间
        /// </summary>
        public DateTime? ContactNextTime { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
