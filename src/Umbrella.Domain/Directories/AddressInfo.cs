/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：地址的实体类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200624
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Directories
* │　类    名：Address
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Directories
{
    /// <summary>
    /// 地址
    /// </summary>
    [Serializable]
    [Table("U_Address")]
    public class AddressInfo : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public AddressInfo()
        {
        }
        [JsonConstructor]
        public AddressInfo(Guid id)
        {
            Id = id;
        }
        public Guid UserId { get; set; }
        /// <summary>
        /// 收件人名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 获取或设置电子邮件
        /// </summary>
        [StringLength(256)]
        public string Email { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        [StringLength(50)]
        public string Mobile { get; set; }

        /// <summary>
        /// 获取或设置省/自治区标识符
        /// </summary>
        public Guid? ProvinceId { get; set; }
        public string ProvinceName { get; set; }
        /// <summary>
        /// 城市ID
        /// </summary>
        public Guid? CityId { get; set; }
        public string CityName { get; set; }
        /// <summary>
        /// 区ID
        /// </summary>
        public Guid? RegionId { get; set; }
        public string RegionName { get; set; }

        /// <summary>
        /// 联系地址1
        /// </summary>
        [StringLength(256)]
        public string Address1 { get; set; }

        /// <summary>
        /// 联系地址2
        /// </summary>
        [StringLength(256)]
        public string Address2 { get; set; }

        /// <summary>
        /// 获取或设置邮政编码
        /// </summary>
        [StringLength(64)]
        public string ZipPostalCode { get; set; }

        /// <summary>
        /// 获取或设置电话号码
        /// </summary>
        [StringLength(64)]
        public string PhoneNumber { get; set; }

        /// <summary>
        /// 获取或设置传真号码
        /// </summary>
        [StringLength(64)]
        public string FaxNumber { get; set; }

        /// <summary>
        /// 是否默认
        /// </summary>
        public bool DefaultStatus { get; set; }

        /// <summary>
        /// 获取或设置自定义属性（有关详细信息，请参阅“AddressAttribute”实体）
        /// </summary>
        [StringLength(1024)]
        public string CustomAttributes { get; set; }

        /// <summary>
        /// 租户
        /// </summary>
        public Guid? TenantId { get; set; }

    }
}
