/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：电话薄实体映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200414
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：PhoneBookDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// PhoneBookDto:电话簿的映射类.
    /// </summary>
    public class PhoneBookDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 个人爱好
        /// </summary>
        public string Hobbies { get; set; } = string.Empty;

        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; } = string.Empty;

        /// <summary>
        /// 传真
        /// </summary>
        public string Fax { get; set; } = string.Empty;

        /// <summary>
        /// 出生日期
        /// </summary>
        public DateTime? DateOfBirth { get; set; }

        /// <summary>
        /// 电话
        /// </summary>
        public string Telephone { get; set; } = string.Empty;

        /// <summary>
        /// 移动电话
        /// </summary>
        public string MobilePhone { get; set; } = string.Empty;

        /// <summary>
        /// 所属ID
        /// </summary>
        public Guid BelongId { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public int CustomerType { get; set; }

        /// <summary>
        /// 婚姻状况
        /// </summary>
        public int MaritalStatus { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        public string CustomerName { get; set; } = string.Empty;

        /// <summary>
        /// 联系人MSN
        /// </summary>
        public string MSN { get; set; } = string.Empty;

        /// <summary>
        /// 联系人QQ
        /// </summary>
        public string QQ { get; set; } = string.Empty;

        /// <summary>
        /// 联系人微信
        /// </summary>
        public string WeChat { get; set; } = string.Empty;

        /// <summary>
        /// 联系人邮箱
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// 是否是私人联系人（用户自行添加的都属于私人）
        /// </summary>
        public bool IsPrivate { get; set; }

        /// <summary>
        /// 性别
        /// </summary>
        public string Gender { get; set; } = string.Empty;

        /// <summary>
        /// 职位
        /// </summary>
        public string Position { get; set; } = string.Empty;

        /// <summary>
        /// 状态
        /// </summary>
        public int State { get; set; }
    }
}
