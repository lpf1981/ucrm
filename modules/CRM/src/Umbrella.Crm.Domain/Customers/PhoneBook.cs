/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：电话薄
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200407
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：PhoneBook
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
    /// PhoneBook:电话薄实体类.
    /// </summary>
    [Serializable]
    [Table("C_M_PhoneBook")]
    public class PhoneBook : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public PhoneBook()
        {
        }
        [JsonConstructor]
        public PhoneBook(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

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
        /// 电话
        /// </summary>
        [StringLength(20)]
        public string Telephone { get; set; } = string.Empty;

        /// <summary>
        /// 移动电话
        /// </summary>
        [StringLength(20)]
        public string MobilePhone { get; set; } = string.Empty;

        /// <summary>
        /// 所属ID
        /// </summary>
        public Guid? BelongId { get; set; }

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
        [StringLength(50)]
        public string CustomerName { get; set; } = string.Empty;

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
        /// 是否是私人联系人（用户自行添加的都属于私人）
        /// </summary>
        public bool IsPrivate { get; set; }

        /// <summary>
        /// 性别
        /// </summary>
        [StringLength(20)]
        public string Gender { get; set; } = string.Empty;

        /// <summary>
        /// 职位
        /// </summary>
        [StringLength(50)]
        public string Position { get; set; } = string.Empty;

        /// <summary>
        /// 状态
        /// </summary>
        public int State { get; set; }
    }
}
