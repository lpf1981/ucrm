/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：创建联系人记录的实体映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200415
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：CreateContactsDto
* └──────────────────────────────────────────────────────────────┘
*/
using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 创建联系人记录的实体映射
    /// </summary>
    public class CreateContactsInfoDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 关联的客户ID
        /// </summary>
        public Guid? CustomerId { get; set; }

        /// <summary>
        /// 负责人
        /// </summary>
        public Guid? OwnerUserId { get; set; }

        /// <summary>
        /// 负责人
        /// </summary>
        public string? OwnerUserName { get; set; }

        /// <summary>
        /// 直属上级
        /// </summary>
        public Guid? ParentId { get; set; }

        /// <summary>
        /// 负责人
        /// </summary>
        public string? ParentName { get; set; }

        /// <summary>
        /// 是否关键决策人
        /// </summary>
        public bool Master { get; set; }

        /// <summary>
        /// 客户名
        /// </summary>
        [JsonProperty("name")]
        public string CustomerName { get; set; } = string.Empty;

        /// <summary>
        /// 个人爱好
        /// </summary>
        [StringLength(200)]
        public string Hobbies { get; set; } = string.Empty;

        /// <summary>
        /// 备注
        /// </summary>
        [StringLength(1000)]
        public string Remarks { get; set; } = string.Empty;

        /// <summary>
        /// 传真
        /// </summary>
        [StringLength(50)]
        public string Fax { get; set; } = string.Empty;

        /// <summary>
        /// 出生日期
        /// </summary>
        public DateTime? DateOfBirth { get; set; }

        /// <summary>
        /// 电话号码
        /// </summary>
        [StringLength(20)]
        public string Telephone { get; set; } = string.Empty;

        /// <summary>
        /// 移动电话
        /// </summary>
        [StringLength(20)]
        [JsonProperty("mobile")]
        public string MobilePhone { get; set; } = string.Empty;

        /// <summary>
        /// 公司ID
        /// </summary>
        public Guid? CompanyID { get; set; }

        /// <summary>
        /// 婚姻状况
        /// </summary>
        public int MaritalStatus { get; set; }

        /// <summary>
        /// 等级
        /// </summary>
        [StringLength(20)]
        public string Grade { get; set; } = string.Empty;

        /// <summary>
        /// 客户编号
        /// </summary>
        [StringLength(64)]
        public string CustomerNumber { get; set; } = string.Empty;

        /// <summary>
        /// 联系人编号
        /// </summary>
        [StringLength(64)]
        public string ContactNumber { get; set; } = string.Empty;

        /// <summary>
        /// 联系人名称
        /// </summary>
        [StringLength(50)]
        [JsonProperty("name")]
        public string ContactName { get; set; } = string.Empty;

        /// <summary>
        /// 联系人MSN
        /// </summary>
        [StringLength(50)]
        public string MSN { get; set; } = string.Empty;

        /// <summary>
        /// 联系人QQ
        /// </summary>
        [StringLength(50)]
        public string QQ { get; set; } = string.Empty;

        /// <summary>
        /// 联系人微信
        /// </summary>
        [StringLength(50)]
        public string WeChat { get; set; } = string.Empty;

        /// <summary>
        /// 联系人邮箱
        /// </summary>
        [StringLength(50)]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// 性别
        /// </summary>
        [JsonProperty("sex")]
        public int Gender { get; set; }

        /// <summary>
        /// 职位
        /// </summary>
        [StringLength(50)]
        [JsonProperty("post")]
        public string Position { get; set; } = string.Empty;

        /// <summary>
        /// 状态
        /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 下一次联系时间
        /// </summary>
        public DateTime? ContactNextTime { get; set; }

        /// <summary>
        /// 地址ID
        /// </summary>
        public Guid? AreaId { get; set; }

        /// <summary>
        /// 详细地址
        /// </summary>
        public string? DetailAddress { get; set; }
    }
}
