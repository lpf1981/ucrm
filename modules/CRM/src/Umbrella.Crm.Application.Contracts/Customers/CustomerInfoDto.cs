/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：客户实体类的映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200331
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：CustomersDto
* └──────────────────────────────────────────────────────────────┘
*/
using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 客户实体类的映射
    /// </summary>
    public class CustomerInfoDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid? UserId { get; set; }

        /// <summary>
        /// 编号
        /// </summary>
        public string CustomerSN { get; set; } = string.Empty;

        /// <summary>
        /// 客户名称
        /// </summary>
        [JsonProperty("userName")]
        public string CustomerName { get; set; } = string.Empty;

        /// <summary>
        /// 等级
        /// </summary>
        [JsonProperty("level")]
        public int Grade { get; set; }

        /// <summary>
        /// 所属行业
        /// </summary>
        [JsonProperty("industryId")]
        public int? Industry { get; set; }

        /// <summary>
        /// 机会来源
        /// </summary>
        public int? Source { get; set; }

        public Guid? AreaId { get; set; }

        /// <summary>
        /// 地区
        /// </summary>
        public string? AreaName { get; set; } = string.Empty;

        /// <summary>
        /// 客户地址
        /// </summary>
        public string? DetailAddress { get; set; } = string.Empty;

        /// <summary>
        /// 地区编码
        /// </summary>
        public string? ZipCode { get; set; } = string.Empty;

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
        public string? ContactLastContent { get; set; }

        /// <summary>
        /// 下次联系时间
        /// </summary>
        public DateTime? ContactNextTime { get; set; }

        public string? Contacts { get; set; }

        /// <summary>
        /// 电话号码
        /// </summary>
        public string? Telephone { get; set; } = string.Empty;

        /// <summary>
        /// 移动电话
        /// </summary>
        public string? Mobile { get; set; } = string.Empty;

        /// <summary>
        /// 联系人QQ
        /// </summary>
        public string? QQ { get; set; } = string.Empty;

        /// <summary>
        /// 联系人微信
        /// </summary>
        public string? WeChat { get; set; } = string.Empty;

        /// <summary>
        /// 联系人邮箱
        /// </summary>
        [StringLength(50)]
        public string? Email { get; set; } = string.Empty;

        /// <summary>
        /// 状态
        /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 成交状态
        /// </summary>
        public int DealStatus { get; set; }

        /// <summary>
        /// 信用度
        /// </summary>
        public float CreditRating { get; set; }

        /// <summary>
        /// 共享人ID
        /// </summary>
        public Guid? ShareBy { get; set; }

        /// <summary>
        /// 负责跟进的人的编号
        /// </summary>
        public Guid? OwnerUserId { get; set; }

        /// <summary>
        /// 负责人的用户名称
        /// </summary>
        public string? OwnerUserName { get; set; }

        /// <summary>
        /// 是否是公开信息
        /// </summary>
        public bool IsPublic { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string? Remarks { get; set; }
    }
}
