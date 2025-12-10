using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Users
{
    [Serializable]
    [Table("U_UserInformation")]
    public class UserInformation : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public UserInformation()
        {
        }
        [JsonConstructor]
        public UserInformation(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 出生日期
        /// </summary>
        [StringLength(64)]
        public string DateOfBirth { get; set; }

        /// <summary>
        /// 完整生日
        /// </summary>
        public DateTime FullDateOfBirth { get; set; }

        /// <summary>
        /// 用户昵称
        /// </summary>
        public string Nickname { get; set; }

        /// <summary>
        /// 用户头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户性别
        /// </summary>
        public int Sex { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public int Point { get; set; }

        /// <summary>
        /// 经验值
        /// </summary>
        public int Experience { get; set; }

        /// <summary>
        /// 用户等级
        /// </summary>
        public Guid? Level { get; set; }

        /// <summary>
        /// 邮编
        /// </summary>
        [StringLength(64)]
        public string ZipPostalCode { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// 名
        /// </summary>
        [StringLength(256)]

        public string FirstName { get; set; }

        /// <summary>
        /// 姓
        /// </summary>
        [StringLength(256)]

        public string LastName { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        [StringLength(640)]
        public string StreetAddress { get; set; }

        /// <summary>
        /// 地址2
        /// </summary>
        [StringLength(640)]
        public string StreetAddress2 { get; set; }

        /// <summary>
        /// 城市
        /// </summary>
        [StringLength(256)]
        public string City { get; set; }

        /// <summary>
        /// 城市ID
        /// </summary>
        public Guid CityId { get; set; }

        /// <summary>
        /// 县，区
        /// </summary>
        [StringLength(256)]
        public string County { get; set; }

        /// <summary>
        /// 国家
        /// </summary>
        [StringLength(256)]
        public string Country { get; set; }

        /// <summary>
        /// 国家ID
        /// </summary>
        public Guid CountryId { get; set; }

        /// <summary>
        /// 省份
        /// </summary>
        [StringLength(256)]
        public string StateProvince { get; set; }

        /// <summary>
        /// 省份ID
        /// </summary>
        public Guid StateProvinceId { get; set; }

        /// <summary>
        /// 电话
        /// </summary>
        [StringLength(64)]
        public string Phone { get; set; }

        /// <summary>
        /// 传真
        /// </summary>
        [StringLength(64)]
        public string Fax { get; set; }

        /// <summary>
        /// 签名
        /// </summary>
        [StringLength(256)]
        public string Signature { get; set; }

        /// <summary>
        /// 上级ID
        /// </summary>
        public Guid? SuperiorId { get; set; }

        /// <summary>
        /// 注册类型
        /// </summary>
        public int RegisterTerminal { get; set; }

        /// <summary>
        /// 用户类型
        /// </summary>
        public int UserType { get; set; } = 0;

        /// <summary>
        /// 最后一次登录IP
        /// </summary>
        public string? LoginIp { get; set; }

        /// <summary>
        /// 最后一次登录时间
        /// </summary>
        public DateTime? LoginTime { get; set; }

        /// <summary>
        /// 是否分销
        /// </summary>
        public bool BrokerageEnabled { get; set; }

        /// <summary>
        /// 用户信息
        /// </summary>
        public IdentityUser User { get; set; }
    }
}
